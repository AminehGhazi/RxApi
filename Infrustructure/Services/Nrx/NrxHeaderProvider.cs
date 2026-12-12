using Application.Dto.Nrx;
using Application.Interfaces.Nrx;
using Infrustructure.Configurations;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Infrustructure.Services.Nrx
{

    public class NrxHeaderProvider
    {
        private readonly NrxOptions _options;

        private readonly INrxDailyKeyProvider  _dailyKeyProvider;


        public NrxHeaderProvider(IOptions<NrxOptions> options, INrxDailyKeyProvider dailyKeyProvider)
        {
            _options = options.Value;
            _dailyKeyProvider = dailyKeyProvider;
        }

        public async Task ApplyAsync(HttpRequestMessage request, NrxRequestHeaders? headers)
        {
            request.Headers.TryAddWithoutValidation("t-id", _options.TId);
            var tKey = await _dailyKeyProvider.GetKeyAsync();
  
            request.Headers.TryAddWithoutValidation("t-key", tKey);

            var realIp = headers?.RealIp ?? _options.RealIp;

            if (!string.IsNullOrWhiteSpace(realIp))
            {
                request.Headers.TryAddWithoutValidation("x-real-ip", realIp);
            }

            if (!string.IsNullOrWhiteSpace(headers?.Stk))
            {
                request.Headers.TryAddWithoutValidation("stk", headers.Stk);
            }

            if (headers?.CustomHeaders != null)
            {
                foreach (var header in headers.CustomHeaders)
                {
                    request.Headers.TryAddWithoutValidation(header.Key, header.Value);
                }
            }
        }
    }

}
