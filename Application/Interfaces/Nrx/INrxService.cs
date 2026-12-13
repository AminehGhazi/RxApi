using Application.Dto.Nrx;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces.Nrx
{
    public interface INrxService
    {
        Task<NrxResponse<StkInfo>> GetStkAsync(StkRequest request, CancellationToken cancellationToken = default);

        Task<NrxResponse<CheckStkInfo>> CheckStkAsync(CheckStkRequest request,string stk,CancellationToken cancellationToken = default);

        Task<NrxResponse<CitizenSessionInfo>> StartCitizenSessionAsync(CitizenSessionRequest request,string stk, CancellationToken cancellationToken = default);

        public Task<NrxResponse<NrxSearchResponse>> SearchItems(NrxSearchRequest request, string stk, CancellationToken cancellationToken = default);

        public Task<NrxResponse<PreCheckResponse>> GetCheckCode(PreCheckRequest request, string stk, CancellationToken cancellationToken = default);

        public Task<NrxResponse<NrxPrescriptionResponse>> SendPrescription(NrxPrescriptionRequest request, string stk, CancellationToken cancellationToken = default);

        public Task<NrxResponse<NrxReferralPrescResponse>> SendRefPrescription(NrxReferralPresRequest request, string stk, CancellationToken cancellationToken = default);
        public Task<NrxResponse<object>> DeletePrescription(NrxDeletePrescRequest request, string stk, CancellationToken cancellationToken = default);

        public Task<NrxResponse<NrxEditPrescResponse>> EditPrescription(NrxEditPrescRequest request, string stk, CancellationToken cancellationToken = default);

    }
}
