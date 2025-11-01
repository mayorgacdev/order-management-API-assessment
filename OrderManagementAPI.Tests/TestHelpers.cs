using OrderManagementAPI.DataTransferObjects;
using System.Text.Json;

namespace OrderManagementAPI.Tests;

internal static class TestHelpers
{
    public static async Task<Dictionary<string, string[]>> ExtractErrorsAsync(HttpResponseMessage response, JsonSerializerOptions options)
    {
        var content = await response.Content.ReadAsStringAsync();
        var errorObj = JsonSerializer.Deserialize<JsonElement>(content, options);
        
        if (errorObj.TryGetProperty("errors", out var errors))
        {
            var errorDict = new Dictionary<string, string[]>();
            foreach (var prop in errors.EnumerateObject())
            {
                var errorArray = prop.Value.EnumerateArray()
                    .Select(e => e.GetString() ?? string.Empty)
                    .ToArray();
                errorDict[prop.Name] = errorArray;
            }
            return errorDict;
        }
        
        // Fallback: try ErrorResponse format
        var errorResponse = JsonSerializer.Deserialize<ErrorResponse>(content, options);
        return errorResponse?.Errors ?? new Dictionary<string, string[]>();
    }
}

