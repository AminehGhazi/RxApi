using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Application.Dto.Nrx;
using Application.Interfaces.Nrx;
using Infrustructure.Configurations;
using Microsoft.Extensions.Options;

public class NrxDailyKeyProvider : INrxDailyKeyProvider
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly NrxOptions _options;

    private readonly SemaphoreSlim _semaphore = new(1, 1);

    private string? _cachedKey;
    private DateTime _expiresAt;

    public NrxDailyKeyProvider(IHttpClientFactory httpClientFactory, IOptions<NrxOptions> options)    {

        _httpClientFactory = httpClientFactory;
        _options = options.Value;
    }

    public async Task<string> GetKeyAsync(CancellationToken cancellationToken = default)
    {
        if (!string.IsNullOrEmpty(_cachedKey) && DateTime.UtcNow < _expiresAt.AddMinutes(-2))
        {
            return _cachedKey;
        }
        await _semaphore.WaitAsync(cancellationToken);
        try
        {
            if (!string.IsNullOrEmpty(_cachedKey) &&  DateTime.UtcNow < _expiresAt.AddMinutes(-2))
            {
                return _cachedKey;
            }
            var client = _httpClientFactory.CreateClient();
            var url = $"{_options.BaseUrl.TrimEnd('/')}/{_options.DailyKeyEndpoint.TrimStart('/')}";
            var credentials = new
            {
                tid = _options.TId,
                un = _options.UserName,
                pw = _options.Password
            };
            var requestBody = new
            {
                row = new
                {
                    json = JsonSerializer.Serialize(credentials)
                }
            };
            var response = await client.PostAsJsonAsync( url,requestBody,  cancellationToken);
            var result = await response.Content.ReadFromJsonAsync<
                NrxResponse<DailyKeyInfo>>(cancellationToken: cancellationToken);
            if (!response.IsSuccessStatusCode ||   result?.ResCode != 1 || string.IsNullOrEmpty(result.Info?.Key))
            {
                throw new Exception(
                    $"NRX Daily Key Error: {result?.ResMessage ?? response.ReasonPhrase}");
            }
            _cachedKey = result.Info.Key;
           _expiresAt = DateTimeOffset
                .FromUnixTimeMilliseconds(result.Info.ExpAtEpoch)
                .UtcDateTime;

            return _cachedKey;
        }
        finally
        {
            _semaphore.Release();
        }
    }
    private class DailyKeyInfo
    {
        [JsonPropertyName("key")]
        public string Key { get; set; } = string.Empty;

        [JsonPropertyName("expAtEpoch")]
        public long ExpAtEpoch { get; set; }
    }
}