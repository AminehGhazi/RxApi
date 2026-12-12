using Application.Dto.Nrx;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces.Nrx
{

    public interface INrxApiClient
    {
        Task<NrxResponse<TInfo>> PostAsync<TRequest, TInfo>(
            string endpoint,
            TRequest request,
            NrxRequestHeaders? headers = null,
            CancellationToken cancellationToken = default);
    }

}
