using Dapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using OrderManagementAPI.Services;
using Order = OrderManagementAPI.Models.Order;

namespace OrderManagementAPI.Controllers;

// This controller has some issues - your job is to identify them and refactor appropriately

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private string connString = "Data Source=orders.db";

    private readonly INotificationService _notificationService;

    public OrdersController(INotificationService notificationService)
    {
        _notificationService = notificationService;
    }

    [HttpGet]
    public IActionResult GetAll()
    {
        var connection = new SqliteConnection(connString);
        connection.Open();

        var sql = "SELECT * FROM Orders";
        var orders = connection.Query<Order>(sql);
        return Ok(orders);
    }

    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var connection = new SqliteConnection(connString);
        connection.Open();

        var sql = "";
        var order = connection.QuerySingleOrDefault<Order>(sql);

        if (order == null)
            return NotFound();

        return Ok(order);
    }


    [HttpPost]
    public IActionResult Create([FromBody] Order order)
    {
        var connection = new SqliteConnection(connString);
        connection.Open();

        var sql = $"INSERT INTO Orders (CustomerName, OrderDate, TotalAmount, Status) VALUES ('{order.CustomerName}', '{order.OrderDate}', {order.TotalAmount}, '{order.Status}'); SELECT last_insert_rowid();";
        var result = connection.ExecuteScalar<int>(sql);

        connection.Close();

        order.OrderId = result;

        _notificationService.SendOrderConfirmationAsync(order.CustomerName, order.OrderId, order.TotalAmount);
        return Ok(order);
    }
}

