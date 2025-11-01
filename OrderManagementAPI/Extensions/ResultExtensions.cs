using Ardalis.Result;
using OrderManagementAPI.DataTransferObjects;
using System.Text.RegularExpressions;

namespace OrderManagementAPI.Extensions;

public static class ResultExtensions
{
    public static ErrorResponse ToErrorResponse(this Result result, string title = "Error on the request")
    {
        var errors = FormatErrors(result.Errors);
        return new ErrorResponse(title, StatusCodes.Status400BadRequest, errors);
    }

    public static ErrorResponse ToErrorResponse<T>(this Result<T> result, string title = "Error on the request")
    {
        var errors = FormatErrors(result.Errors);
        return new ErrorResponse(title, StatusCodes.Status400BadRequest, errors);
    }

    public static Microsoft.AspNetCore.Http.IResult ToCreatedResult<T>(this Result<T> result, string locationUri)
    {
        if (!result.IsSuccess)
        {
            return Results.BadRequest(result.ToErrorResponse());
        }

        return Results.Created(locationUri, result.Value);
    }

    public static Microsoft.AspNetCore.Http.IResult ToOkOrBadRequest<T>(this Result<T> result)
    {
        if (!result.IsSuccess)
        {
            return Results.BadRequest(result.ToErrorResponse());
        }

        return Results.Ok(result.Value);
    }

    public static Microsoft.AspNetCore.Http.IResult ToOkOrNotFound<T>(this Result<T> result, string notFoundMessage = "Resource not found")
    {
        if (!result.IsSuccess)
        {
            if (result.Value == null && !result.Errors.Any())
            {
                return Results.NotFound(result.ToErrorResponse(notFoundMessage));
            }

            return Results.BadRequest(result.ToErrorResponse("Error retrieving resource"));
        }

        return Results.Ok(result.Value);
    }

    private static Dictionary<string, string[]> FormatErrors(IEnumerable<string> errors)
    {
        var errorDictionary = new Dictionary<string, List<string>>();
        var generalErrors = new List<string>();

        foreach (var error in errors)
        {
            var match = Regex.Match(error, @"^(.+?):\s*(.+)$");

            if (match.Success)
            {
                var propertyName = match.Groups[1].Value.Trim();
                var errorMessage = match.Groups[2].Value.Trim();

                if (!string.IsNullOrWhiteSpace(propertyName))
                {
                    if (!errorDictionary.ContainsKey(propertyName))
                    {
                        errorDictionary[propertyName] = new List<string>();
                    }
                    errorDictionary[propertyName].Add(errorMessage);
                }
                else
                {
                    generalErrors.Add(error);
                }
            }
            else
            {
                generalErrors.Add(error);
            }
        }

        var formattedErrors = errorDictionary.ToDictionary(
            kvp => kvp.Key,
            kvp => kvp.Value.ToArray());

        if (generalErrors.Any())
        {
            formattedErrors["General"] = generalErrors.ToArray();
        }

        return formattedErrors.Count > 0
            ? formattedErrors
            : new Dictionary<string, string[]> { { "General", errors.ToArray() } };
    }
}

