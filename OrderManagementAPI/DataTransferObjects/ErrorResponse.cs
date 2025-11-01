namespace OrderManagementAPI.DataTransferObjects;

public record ErrorResponse(
    string Title,
    int Status,
    Dictionary<string, string[]> Errors);

