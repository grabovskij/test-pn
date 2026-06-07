using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using PnMaterials.Contracts;

namespace PnMaterials.Client.Services.Api;

/// <summary>
/// Базовый компонент доступа к WebApi: отправка запросов, разбор <see cref="ApiResponse{T}"/>,
/// возврат <see cref="Result{T}"/>.
/// </summary>
public abstract class ApiClientBase
{
    private readonly HttpClient _http;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        Converters = { new JsonStringEnumConverter(JsonNamingPolicy.CamelCase) },
        PropertyNameCaseInsensitive = true
    };

    protected ApiClientBase(HttpClient http)
    {
        _http = http;
    }

    protected async Task<Result<T>> GetAsync<T>(string url)
    {
        try
        {
            var response = await _http.GetAsync(url);
            return await ParseResponseAsync<T>(response);
        }
        catch (HttpRequestException ex)
        {
            return ConnectionError<T>(ex);
        }
    }

    protected async Task<Result<T>> PostAsync<T>(string url, object body)
    {
        try
        {
            var response = await _http.PostAsJsonAsync(url, body, JsonOptions);
            return await ParseResponseAsync<T>(response);
        }
        catch (HttpRequestException ex)
        {
            return ConnectionError<T>(ex);
        }
    }

    protected async Task<Result<T>> PutAsync<T>(string url, object body)
    {
        try
        {
            var response = await _http.PutAsJsonAsync(url, body, JsonOptions);
            return await ParseResponseAsync<T>(response);
        }
        catch (HttpRequestException ex)
        {
            return ConnectionError<T>(ex);
        }
    }

    protected async Task<Result<T>> DeleteAsync<T>(string url)
    {
        try
        {
            var response = await _http.DeleteAsync(url);
            return await ParseResponseAsync<T>(response);
        }
        catch (HttpRequestException ex)
        {
            return ConnectionError<T>(ex);
        }
    }

    private static Result<T> ConnectionError<T>(HttpRequestException ex)
    {
        return Result<T>.Failure(new ApiError
        {
            Code = ErrorCodes.InternalError,
            Message = $"Не удалось подключиться к серверу: {ex.Message}"
        });
    }

    private static async Task<Result<T>> ParseResponseAsync<T>(HttpResponseMessage response)
    {
        var apiResponse = await response.Content.ReadFromJsonAsync<ApiResponse<T>>(JsonOptions);

        if (apiResponse is null)
        {
            return Result<T>.Failure(new ApiError
            {
                Code = ErrorCodes.InternalError,
                Message = "Не удалось разобрать ответ сервера."
            });
        }

        if (apiResponse.Success && apiResponse.Data is not null)
        {
            return Result<T>.Success(apiResponse.Data);
        }

        return Result<T>.Failure(apiResponse.Error ?? new ApiError
        {
            Code = ErrorCodes.InternalError,
            Message = "Сервер вернул ошибку без описания."
        });
    }
}
