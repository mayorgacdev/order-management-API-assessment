namespace OrderManagementAPI.Repository;

using OrderManagementAPI.Interfaces;
using OrderManagementAPI.DataTransferObjects;
using System.Threading.Tasks;
using System.Collections.Generic;
using Dapper;
using System.Text;

public class OrderRepository(ISqliteStore sqliteStore) : IOrderRepository
{
    public async Task<int> CreateOrderAsync(CreateOrderRequest order)
    {
        var createOrderSql = @"
            INSERT INTO Orders (CustomerName, OrderDate, TotalAmount, Status)
            VALUES (@CustomerName, @OrderDate, @TotalAmount, @Status);
            SELECT last_insert_rowid();";

        using var connection = sqliteStore.CreateConnectionFactory();
        connection.Open();
        var orderId = await connection.ExecuteScalarAsync<int>(createOrderSql, order);
        connection.Close();
        return orderId;
    }

    public async Task<IEnumerable<OrderInfo>> GetAllOrdersAsync(QueryOrderRequest? queryRequest = null)
    {
        queryRequest ??= new QueryOrderRequest(null, null, null, null, null, null, null);

        var sqlBuilder = new StringBuilder("""
            SELECT OrderId, CustomerName, OrderDate, TotalAmount, Status
            FROM Orders
            WHERE 1 = 1
            """);

        var parameters = new DynamicParameters();

        if (queryRequest.OrderId.HasValue)
        {
            sqlBuilder.Append(" AND OrderId = @OrderId");
            parameters.Add("OrderId", queryRequest.OrderId.Value);
        }

        if (!string.IsNullOrWhiteSpace(queryRequest.CustomerName))
        {
            sqlBuilder.Append(" AND CustomerName LIKE @CustomerName");
            parameters.Add("CustomerName", $"%{queryRequest.CustomerName.Trim()}%");
        }

        if (queryRequest.OrderDateFrom.HasValue)
        {
            sqlBuilder.Append(" AND OrderDate >= @OrderDateFrom");
            parameters.Add("OrderDateFrom", queryRequest.OrderDateFrom.Value);
        }

        if (queryRequest.OrderDateTo.HasValue)
        {
            sqlBuilder.Append(" AND OrderDate <= @OrderDateTo");
            parameters.Add("OrderDateTo", queryRequest.OrderDateTo.Value);
        }

        if (queryRequest.MinTotalAmount.HasValue)
        {
            sqlBuilder.Append(" AND TotalAmount >= @MinTotalAmount");
            parameters.Add("MinTotalAmount", queryRequest.MinTotalAmount.Value);
        }

        if (queryRequest.MaxTotalAmount.HasValue)
        {
            sqlBuilder.Append(" AND TotalAmount <= @MaxTotalAmount");
            parameters.Add("MaxTotalAmount", queryRequest.MaxTotalAmount.Value);
        }

        if (!string.IsNullOrWhiteSpace(queryRequest.Status))
        {
            sqlBuilder.Append(" AND Status = @Status");
            parameters.Add("Status", queryRequest.Status.Trim());
        }

        var pageNumber = queryRequest.PageNumber < 1 ? 1 : queryRequest.PageNumber;
        var pageSize = queryRequest.PageSize < 1 ? 10 : queryRequest.PageSize;

        sqlBuilder.Append(" ORDER BY OrderDate DESC");
        sqlBuilder.Append(" LIMIT @PageSize OFFSET @Offset");
        parameters.Add("PageSize", pageSize);
        parameters.Add("Offset", (pageNumber - 1) * pageSize);

        using var connection = sqliteStore.CreateConnectionFactory();
        connection.Open();
        var orderRows = await connection.QueryAsync<OrderRow>(sqlBuilder.ToString(), parameters);
        connection.Close();

        var orders = orderRows.Select(row => new OrderInfo(
            row.OrderId,
            row.CustomerName,
            ParseDateTime(row.OrderDate),
            row.TotalAmount,
            row.Status));

        return orders;
    }

    public async Task<OrderInfo?> GetOrderByIdAsync(int orderId)
    {
        var sql = "SELECT OrderId, CustomerName, OrderDate, TotalAmount, Status FROM Orders WHERE OrderId = @OrderId";
        using var connection = sqliteStore.CreateConnectionFactory();
        connection.Open();
        var orderRow = await connection.QuerySingleOrDefaultAsync<OrderRow>(sql, new { OrderId = orderId });
        connection.Close();

        if (orderRow == null)
        {
            return null;
        }

        return new OrderInfo(
            orderRow.OrderId,
            orderRow.CustomerName,
            ParseDateTime(orderRow.OrderDate),
            orderRow.TotalAmount,
            orderRow.Status);
    }

    private static DateTime ParseDateTime(string dateString)
    {
        // SQLite stores dates as TEXT in format "yyyy-MM-dd HH:mm:ss"
        if (DateTime.TryParse(dateString, out var result))
        {
            return result;
        }

        // Fallback: try parsing with specific format
        if (DateTime.TryParseExact(dateString, "yyyy-MM-dd HH:mm:ss", null,
            System.Globalization.DateTimeStyles.None, out var parsedDate))
        {
            return parsedDate;
        }

        throw new FormatException($"Unable to parse date: {dateString}");
    }

    public async Task<int> GetTotalCountAsync(QueryOrderRequest queryRequest)
    {
        var sqlBuilder = new StringBuilder("""
            SELECT COUNT(*)
            FROM Orders
            WHERE 1 = 1
            """);

        var parameters = new DynamicParameters();

        if (queryRequest.OrderId.HasValue)
        {
            sqlBuilder.Append(" AND OrderId = @OrderId");
            parameters.Add("OrderId", queryRequest.OrderId.Value);
        }

        if (!string.IsNullOrWhiteSpace(queryRequest.CustomerName))
        {
            sqlBuilder.Append(" AND CustomerName LIKE @CustomerName");
            parameters.Add("CustomerName", $"%{queryRequest.CustomerName.Trim()}%");
        }

        if (queryRequest.OrderDateFrom.HasValue)
        {
            sqlBuilder.Append(" AND OrderDate >= @OrderDateFrom");
            parameters.Add("OrderDateFrom", queryRequest.OrderDateFrom.Value);
        }

        if (queryRequest.OrderDateTo.HasValue)
        {
            sqlBuilder.Append(" AND OrderDate <= @OrderDateTo");
            parameters.Add("OrderDateTo", queryRequest.OrderDateTo.Value);
        }

        if (queryRequest.MinTotalAmount.HasValue)
        {
            sqlBuilder.Append(" AND TotalAmount >= @MinTotalAmount");
            parameters.Add("MinTotalAmount", queryRequest.MinTotalAmount.Value);
        }

        if (queryRequest.MaxTotalAmount.HasValue)
        {
            sqlBuilder.Append(" AND TotalAmount <= @MaxTotalAmount");
            parameters.Add("MaxTotalAmount", queryRequest.MaxTotalAmount.Value);
        }

        if (!string.IsNullOrWhiteSpace(queryRequest.Status))
        {
            sqlBuilder.Append(" AND Status = @Status");
            parameters.Add("Status", queryRequest.Status.Trim());
        }

        using var connection = sqliteStore.CreateConnectionFactory();
        connection.Open();
        var count = await connection.QuerySingleAsync<int>(sqlBuilder.ToString(), parameters);
        connection.Close();

        return count;
    }
}