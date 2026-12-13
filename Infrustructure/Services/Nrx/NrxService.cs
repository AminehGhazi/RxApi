using Application.Dto.Nrx;
using Application.Interfaces.Nrx;
using Infrustructure.Configurations;
using Microsoft.Extensions.Options;

namespace Infrastructure.Services.Nrx;

public class NrxService : INrxService
{
    private readonly INrxApiClient _apiClient;
    private readonly NrxOptions _options;

    public NrxService(INrxApiClient apiClient, IOptions<NrxOptions> options)
    {
        _apiClient = apiClient;
        _options = options.Value;
    }

    public Task<NrxResponse<StkInfo>> GetStkAsync(StkRequest request, CancellationToken cancellationToken = default)
    {
        return _apiClient.PostAsync<StkRequest, StkInfo>(_options.StkEndpoint,request, cancellationToken: cancellationToken);
    }

    public Task<NrxResponse<CheckStkInfo>> CheckStkAsync( CheckStkRequest request,string stk,CancellationToken cancellationToken = default)
    {
        return _apiClient.PostAsync<CheckStkRequest, CheckStkInfo>( _options.CheckStkEndpoint, request, cancellationToken: cancellationToken);
    }

    public Task<NrxResponse<CitizenSessionInfo>> StartCitizenSessionAsync(CitizenSessionRequest request, string stk, CancellationToken cancellationToken)
    {
        return _apiClient.PostAsync<CitizenSessionRequest, CitizenSessionInfo>( _options.CitizenSessionEndpoint,request,new NrxRequestHeaders { Stk = stk }, cancellationToken: cancellationToken);
    }

    public Task<NrxResponse<NrxSearchResponse>> SearchItems(NrxSearchRequest request, string stk, CancellationToken cancellationToken=default)
    {
        return _apiClient.PostAsync<NrxSearchRequest, NrxSearchResponse>(_options.CitizenSessionEndpoint, request, new NrxRequestHeaders { Stk = stk }, cancellationToken: cancellationToken);
    }

    public Task<NrxResponse<PreCheckResponse>> GetCheckCode(PreCheckRequest request, string stk, CancellationToken cancellationToken = default)
    {
        return _apiClient.PostAsync<PreCheckRequest, PreCheckResponse>(_options.CitizenSessionEndpoint, request, new NrxRequestHeaders { Stk = stk }, cancellationToken: cancellationToken);
    }

    public Task<NrxResponse<NrxPrescriptionResponse>> SendPrescription(NrxPrescriptionRequest request, string stk, CancellationToken cancellationToken = default)
    {
        return _apiClient.PostAsync<NrxPrescriptionRequest, NrxPrescriptionResponse>(_options.CitizenSessionEndpoint, request, new NrxRequestHeaders { Stk = stk }, cancellationToken: cancellationToken);
    }

    public Task<NrxResponse<NrxReferralPrescResponse>> SendRefPrescription(NrxReferralPresRequest request, string stk, CancellationToken cancellationToken = default)
    {
        return _apiClient.PostAsync<NrxReferralPresRequest, NrxReferralPrescResponse>(_options.CitizenSessionEndpoint, request, new NrxRequestHeaders { Stk = stk }, cancellationToken: cancellationToken);
    }

    public Task<NrxResponse<object>> DeletePrescription(NrxDeletePrescRequest request, string stk, CancellationToken cancellationToken = default)
    {
        return _apiClient.PostAsync<NrxDeletePrescRequest, object>(_options.CitizenSessionEndpoint, request, new NrxRequestHeaders { Stk = stk }, cancellationToken: cancellationToken);
    }
    public Task<NrxResponse<NrxEditPrescResponse>> EditPrescription(NrxEditPrescRequest request, string stk, CancellationToken cancellationToken = default)
    {
        return _apiClient.PostAsync<NrxEditPrescRequest, NrxEditPrescResponse>(_options.CitizenSessionEndpoint, request, new NrxRequestHeaders { Stk = stk }, cancellationToken: cancellationToken);
    }
}