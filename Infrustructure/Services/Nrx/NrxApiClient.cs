using Application.Dto.Nrx;
using Application.Interfaces.Nrx;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Infrustructure.Services.Nrx
{

    public class NrxApiClient : INrxApiClient
    {
        private readonly HttpClient _httpClient;
        private readonly NrxHeaderProvider _headerProvider;

        public NrxApiClient(
            HttpClient httpClient,
            NrxHeaderProvider headerProvider)
        {
            _httpClient = httpClient;
            _headerProvider = headerProvider;
        }

        public async Task<NrxResponse<TInfo>> PostAsync<TRequest, TInfo>(string endpoint,TRequest request,NrxRequestHeaders? headers = null,
            CancellationToken cancellationToken = default)
        {
            using var httpRequest = new HttpRequestMessage(HttpMethod.Post, endpoint);

            if (headers?.IncludeAuthHeaders != false)
            {
               await   _headerProvider.ApplyAsync(httpRequest, headers);
            }
           httpRequest.Content = JsonContent.Create(request);
           using var httpResponse = await _httpClient.SendAsync(httpRequest,cancellationToken);
            var responseBody = await httpResponse.Content.ReadAsStringAsync(cancellationToken);
            if (string.IsNullOrWhiteSpace(responseBody))
            {
                throw new InvalidOperationException("Nrx returned an empty response.");
            }
            try
            {
                var result = JsonSerializer.Deserialize<NrxResponse<TInfo>>(
                    responseBody,new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

                if (result == null)
                    throw new JsonException("Response is null.");
                return result;
            }
            catch (JsonException ex)
            {
                throw new InvalidOperationException(
                    $"Invalid Nrx response. HTTP Status: {(int)httpResponse.StatusCode}",
                    ex);
            }
        }
    }

}
