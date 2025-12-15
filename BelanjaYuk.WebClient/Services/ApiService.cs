using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace BelanjaYuk.WebClient.Services;

public class ApiService : IApiService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<ApiService> _logger;

    public ApiService(HttpClient httpClient, ILogger<ApiService> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    private void SetAuthorizationHeader(string? token)
    {
        if (!string.IsNullOrEmpty(token))
        {
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }
        else
        {
            _httpClient.DefaultRequestHeaders.Authorization = null;
        }
    }

    public async Task<T?> GetAsync<T>(string endpoint, string? token = null)
    {
        try
        {
            SetAuthorizationHeader(token);
            var response = await _httpClient.GetAsync($"/api/v1/{endpoint}");
            return await HandleResponse<T>(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in GET {Endpoint}", endpoint);
            return default;
        }
    }

    public async Task<T?> PostAsync<T>(string endpoint, object data, string? token = null)
    {
        try
        {
            SetAuthorizationHeader(token);
            var json = JsonSerializer.Serialize(data);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync($"/api/v1/{endpoint}", content);
            return await HandleResponse<T>(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in POST {Endpoint}", endpoint);
            return default;
        }
    }

    public async Task<T?> PutAsync<T>(string endpoint, object data, string? token = null)
    {
        try
        {
            SetAuthorizationHeader(token);
            var json = JsonSerializer.Serialize(data);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PutAsync($"/api/v1/{endpoint}", content);
            return await HandleResponse<T>(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in PUT {Endpoint}", endpoint);
            return default;
        }
    }

    public async Task<bool> DeleteAsync(string endpoint, string? token = null)
    {
        try
        {
            SetAuthorizationHeader(token);
            var response = await _httpClient.DeleteAsync($"/api/v1/{endpoint}");
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in DELETE {Endpoint}", endpoint);
            return false;
        }
    }

    public async Task<T?> PostFormDataAsync<T>(string endpoint, MultipartFormDataContent content, string? token = null)
    {
        try
        {
            SetAuthorizationHeader(token);
            var response = await _httpClient.PostAsync($"/api/v1/{endpoint}", content);
            return await HandleResponse<T>(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in POST FormData {Endpoint}", endpoint);
            return default;
        }
    }

    private async Task<T?> HandleResponse<T>(HttpResponseMessage response)
    {
        var content = await response.Content.ReadAsStringAsync();

        if (response.IsSuccessStatusCode)
        {
            if (string.IsNullOrEmpty(content))
                return default;

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            return JsonSerializer.Deserialize<T>(content, options);
        }

        _logger.LogWarning("API request failed: {StatusCode} - {Content}", response.StatusCode, content);
        return default;
    }
}

