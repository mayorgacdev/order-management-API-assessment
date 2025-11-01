# Order Creation Flow Documentation

## Complete Flow Analysis: POST /api/orders

This document describes the complete flow from endpoint to event handling, including all MediatR components and dependencies.

### Flow Diagram

```
POST /api/orders
  ↓
CreateOrderRequest (DTO)
  ↓
CreateOrderCommand (MediatR Command)
  ↓
ValidationBehavior (Pipeline Behavior)
  ├─→ Finds IValidator<CreateOrderCommand> → CreateOrderCommandValidator
  ├─→ CreateOrderCommandValidator uses CreateOrderRequestValidator
  └─→ If validation fails → Returns Result<OrderInfo>.Error(...)
      If validation passes → Continues to handler
  ↓
CreateOrderCommandHandler
  ├─→ Creates order via IOrderRepository
  ├─→ Publishes OrderCreatedEvent via IMediator.Publish()
  └─→ Returns Result<OrderInfo>.Success(orderInfo)
  ↓
OrderCreatedEventHandler (Notification Handler)
  └─→ Sends notification via INotificationService
  ↓
Endpoint returns HTTP Response
  ├─→ Success (201 Created) → Returns orderInfo
  └─→ Error (400 BadRequest) → Returns ErrorResponse with formatted errors
```

### Detailed Step-by-Step Flow

#### 1. Endpoint: POST /api/orders

**File:** `OrderEndpointExtensions.cs`

```csharp
app.MapPost("/api/orders", async (
    CreateOrderRequest orderRequest,
    IMediator mediator) =>
{
    var command = new CreateOrderCommand(orderRequest);
    var result = await mediator.Send(command);
    
    if (!result.IsSuccess)
    {
        return Results.BadRequest(result.ToErrorResponse("Error creating order"));
    }
    
    return Results.Created($"/api/orders/{result.Value.OrderId}", result.Value);
});
```

**What happens:**
- Receives `CreateOrderRequest` from HTTP request body
- Creates `CreateOrderCommand` wrapping the request
- Sends command to MediatR using `mediator.Send(command)`
- If result is unsuccessful, formats errors using `ToErrorResponse()` extension
- If successful, returns 201 Created with the order info

**Dependencies:**
- `IMediator` - Injected by ASP.NET Core DI (registered by MediatR)

---

#### 2. ValidationBehavior (Pipeline Behavior)

**File:** `Behaviors/ValidationBehavior.cs`

**Purpose:** Intercepts all MediatR requests before they reach handlers to perform validation.

**How it works:**
1. MediatR pipeline invokes `ValidationBehavior.Handle()` before the command handler
2. Behavior searches for all `IValidator<TRequest>` implementations (via DI)
3. For `CreateOrderCommand`, it finds `CreateOrderCommandValidator`
4. Executes all validators found
5. If validation fails:
   - Formats errors as "PropertyName: ErrorMessage"
   - Creates `Result<OrderInfo>.Error(string[])` using reflection
   - Returns error result immediately (handler never runs)
6. If validation passes:
   - Calls `next()` to continue to the handler

**Registered as:**
```csharp
services.AddTransient(typeof(IPipelineBehavior<,>), typeof(Behaviors.ValidationBehavior<,>));
```

**Dependencies:**
- `IEnumerable<IValidator<TRequest>>` - Injected by DI (validators registered by FluentValidation)
- `ILogger<ValidationBehavior<TRequest, TResponse>>` - Injected by ASP.NET Core DI

---

#### 3. CreateOrderCommandValidator

**File:** `Validators/CreateOrderCommandValidator.cs`

**Purpose:** Validates the `CreateOrderCommand` structure.

**Validation rules:**
- `OrderRequest` must not be null
- Uses `CreateOrderRequestValidator` to validate the inner `OrderRequest`

**Registered by:**
- `services.AddValidatorsFromAssemblyContaining<CreateOrderRequestValidator>()`
- Registered as `IValidator<CreateOrderCommand>`

---

#### 4. CreateOrderRequestValidator

**File:** `Validators/CreateOrderRequestValidator.cs`

**Purpose:** Validates the order request properties.

**Validation rules:**
- `CustomerName`: Required, max 200 chars, letters and spaces only
- `OrderDate`: Required, not in future, not more than 10 years ago
- `TotalAmount`: Greater than 0, max 1,000,000
- `Status`: Required, must be one of: Pending, Processing, Shipped, Delivered, Cancelled

**Registered by:**
- `services.AddValidatorsFromAssemblyContaining<CreateOrderRequestValidator>()`
- Registered as `IValidator<CreateOrderRequest>`

---

#### 5. CreateOrderCommandHandler

**File:** `Handlers/CreateOrderCommandHandler.cs`

**Purpose:** Handles the business logic for creating an order.

**How it works:**
1. Receives `CreateOrderCommand` (after validation passes)
2. Creates order in database via `IOrderRepository.CreateOrderAsync()`
3. If `orderId <= 0`, returns error result
4. Creates `OrderInfo` DTO with order details
5. Creates and publishes `OrderCreatedEvent` via `mediator.Publish()`
6. Returns `Result<OrderInfo>.Success(orderInfo)`

**Registered by:**
- `services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(...))`
- Automatically registered as `IRequestHandler<CreateOrderCommand, Result<OrderInfo>>`

**Dependencies:**
- `IOrderRepository` - Injected by DI (registered as Scoped)
- `IMediator` - Injected by DI (registered by MediatR)
- `ILogger<CreateOrderCommandHandler>` - Injected by ASP.NET Core DI

---

#### 6. OrderCreatedEvent

**File:** `Events/OrderCreatedEvent.cs`

**Purpose:** Domain event published when an order is successfully created.

```csharp
public record OrderCreatedEvent(
    int OrderId,
    string CustomerName,
    decimal TotalAmount,
    string Status,
    DateTime OrderDate) : INotification;
```

**Implements:** `INotification` (MediatR interface for events)

---

#### 7. OrderCreatedEventHandler

**File:** `Handlers/OrderCreatedEventHandler.cs`

**Purpose:** Handles the order created event and sends notification.

**How it works:**
1. Receives `OrderCreatedEvent` notification (automatically invoked by MediatR)
2. Calls `INotificationService.SendOrderConfirmationAsync()`
3. Logs success or failure
4. If exception occurs, logs error but doesn't throw (event processing failure doesn't affect order creation)

**Registered by:**
- `services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(...))`
- Automatically registered as `INotificationHandler<OrderCreatedEvent>`

**Dependencies:**
- `INotificationService` - Injected by DI (registered as Scoped)
- `ILogger<OrderCreatedEventHandler>` - Injected by ASP.NET Core DI

---

### Dependency Registration Summary

All dependencies are registered in `ServiceCollectionExtensions.cs`:

#### Core Services:
- ✅ `ISqliteStore` → `SqliteStore` (Singleton)
- ✅ `IOrderRepository` → `OrderRepository` (Scoped)
- ✅ `INotificationService` → `EmailNotificationService` (Scoped)

#### MediatR:
- ✅ `IMediator` (Singleton) - Registered automatically by `AddMediatR()`
- ✅ `CreateOrderCommandHandler` - Registered automatically as `IRequestHandler<CreateOrderCommand, Result<OrderInfo>>`
- ✅ `OrderCreatedEventHandler` - Registered automatically as `INotificationHandler<OrderCreatedEvent>`

#### Pipeline Behaviors:
- ✅ `ValidationBehavior<TRequest, TResponse>` - Registered as `IPipelineBehavior<,>` (Transient)

#### FluentValidation:
- ✅ `CreateOrderRequestValidator` - Registered as `IValidator<CreateOrderRequest>` (Transient)
- ✅ `CreateOrderCommandValidator` - Registered as `IValidator<CreateOrderCommand>` (Transient)

### Error Handling Flow

#### Validation Errors:
1. `ValidationBehavior` catches validation failures
2. Formats errors as "PropertyName: ErrorMessage"
3. Returns `Result<OrderInfo>.Error(string[])`
4. Endpoint receives error result
5. `ToErrorResponse()` extension formats errors into `ErrorResponse` DTO
6. Returns HTTP 400 BadRequest with formatted errors

#### Business Logic Errors:
1. `CreateOrderCommandHandler` catches exceptions
2. Returns `Result<OrderInfo>.Error(message)`
3. Endpoint receives error result
4. Returns HTTP 400 BadRequest with error message

#### Event Processing Errors:
1. `OrderCreatedEventHandler` catches exceptions
2. Logs error but doesn't throw
3. Order creation still succeeds (event processing is fire-and-forget)

### Result Extension Methods

**File:** `Extensions/ResultExtensions.cs`

Provides reusable methods to convert `Result<T>` to HTTP responses:

- `ToErrorResponse()` - Converts `Result` errors to `ErrorResponse` DTO
- `ToCreatedResult()` - Converts successful result to HTTP 201 Created
- `ToOkOrBadRequest()` - Converts result to HTTP 200 OK or 400 BadRequest

### Testing the Flow

To verify all dependencies are registered:

1. **IMediator** should be available in endpoint
2. **ValidationBehavior** should intercept and validate requests
3. **CreateOrderCommandHandler** should handle valid commands
4. **OrderCreatedEventHandler** should receive and process events
5. **All validators** should be discovered and used by ValidationBehavior

All registrations happen automatically via:
- `AddMediatR()` - Scans assembly for handlers
- `AddValidatorsFromAssemblyContaining()` - Scans assembly for validators
- `AddTransient(typeof(IPipelineBehavior<,>), ...)` - Registers pipeline behavior

