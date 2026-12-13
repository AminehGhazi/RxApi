using Application.Interfaces;
using Microsoft.Extensions.Logging;
using Asp.Versioning.Conventions;
using Microsoft.AspNetCore.Mvc;
using psdAdapter.Extensions;
using Application.Interfaces.Nrx;
using Application.Dto.Nrx;
using System.Reflection.Metadata;
using Api.Attributes;
using Microsoft.AspNetCore.Diagnostics;

namespace Api
{

    public static class nRxEndpoint
    {
        public static void Implement(WebApplication app)
        {
            var versionSet = app.NewApiVersionSet()
              .HasApiVersion(1.0)
              .ReportApiVersions()
              .Build();
            //-----------------------------------دریافت توکن ----------------------------
            app.MapPost("api/v{version:apiVersion}/Nrx/GetStk", async (INrxService pNrxRepo,  ILogger <Program> logger) =>
            {
                try
                {
                    var vSdkRequest = new StkRequest { ClientAgentInfo = "" };
                    var vSdkObject = await pNrxRepo.GetStkAsync(vSdkRequest);

                    return ApiResponse<NrxResponse<StkInfo>?>.Success(vSdkObject).SendResult();
                }
                catch (Exception ex)
                {
                   var vObj=ApiResponse<object>.Fail(ex.Message.ToString(), "250");
                    return ApiResponse<object>.Fail(ex.Message.ToString(), "250").SendResult();
                    //return Results.Json(vObj, statusCode: 502);
                }

            }).WithTags("Nrx").WithName("GetStk").WithMetadata(new ApiLogAttribute()).WithApiVersionSet(versionSet).MapToApiVersion(1.0);
            //---------------------------صحت توکن امن کاربری ---------------------------------
            app.MapPost("api/v{version:apiVersion}/Nrx/CheckStk", async (INrxService pNrxRepo,  ILogger<Program> logger) =>
            {
                try
                {
                    string vStk = "";
                    var vCheckSdkRequest = new CheckStkRequest  {Stk=vStk };
                    var vSdkObject = await pNrxRepo.CheckStkAsync(vCheckSdkRequest,vStk);
                    return ApiResponse<NrxResponse<CheckStkInfo>>.Success(vSdkObject).SendResult();
                }
                catch (Exception ex)
                {
                     return ApiResponse<object>.Fail(ex.Message.ToString(), "250").SendResult();
     
                }

            }).WithTags("Nrx").WithName("CheckStk").WithMetadata(new ApiLogAttribute()).WithApiVersionSet(versionSet).MapToApiVersion(1.0);

            //---------------------------نشست شهروندی ---------------------------------
            app.MapPost("api/v{version:apiVersion}/Nrx/CitizenSession", async (string Nn, INrxService pNrxRepo, ILogger<Program> logger) =>
            {
                try
                {
                    string vStk = "";
                    var vCitizenSessionRequest = new CitizenSessionRequest { Nn  = Nn };
                    var vCitizenObject = await pNrxRepo.StartCitizenSessionAsync(vCitizenSessionRequest, vStk);
                    return ApiResponse<NrxResponse<CitizenSessionInfo>>.Success(vCitizenObject).SendResult();
                }
                catch (Exception ex)
                {
                    return ApiResponse<object>.Fail(ex.Message.ToString(), "250").SendResult();

                }

            }).WithTags("Nrx").WithName("CitizenSession").WithMetadata(new ApiLogAttribute()).WithApiVersionSet(versionSet).MapToApiVersion(1.0);
            //---------------------------جستجوی دار خدمات ---------------------------------
            app.MapPost("api/v{version:apiVersion}/Nrx/SearchItems", async (NrxSearchRequest SearchRequest, INrxService pNrxRepo, ILogger<Program> logger) =>
            {
                try
                {
                    string vStk = "";
                     var vSearchObject = await pNrxRepo.SearchItems(SearchRequest, vStk);
                    return ApiResponse<NrxResponse<NrxSearchResponse>>.Success(vSearchObject).SendResult();
                }
                catch (Exception ex)
                {
                    return ApiResponse<object>.Fail(ex.Message.ToString(), "250").SendResult();

                }

            }).WithTags("Nrx").WithName("SearchItems").WithMetadata(new ApiLogAttribute()).WithApiVersionSet(versionSet).MapToApiVersion(1.0);
            //--------------------------- دریافت چک کد  ---------------------------------
            app.MapPost("api/v{version:apiVersion}/Nrx/GetCheckCode", async (PreCheckRequest CheckCodeRequest, INrxService pNrxRepo, ILogger<Program> logger) =>
            {
                try
                {
                    string vStk = "";
                    var vSearchResponse = await pNrxRepo.GetCheckCode(CheckCodeRequest, vStk);
                    return ApiResponse<NrxResponse<PreCheckResponse>>.Success(vSearchResponse).SendResult();
                }
                catch (Exception ex)
                {
                    return ApiResponse<object>.Fail(ex.Message.ToString(), "250").SendResult();

                }

            }).WithTags("Nrx").WithName("GetCheckCode").WithMetadata(new ApiLogAttribute()).WithApiVersionSet(versionSet).MapToApiVersion(1.0);

            //---------------------------ارسال نسخه   ---------------------------------
            app.MapPost("api/v{version:apiVersion}/Nrx/SendPrescription", async (NrxPrescriptionRequest Prescription, INrxService pNrxRepo, ILogger<Program> logger) =>
            {
                try
                {
                    string vStk = "";
                    var vPrescriptionResponse = await pNrxRepo.SendPrescription(Prescription, vStk);
                    return ApiResponse<NrxResponse<NrxPrescriptionResponse>>.Success(vPrescriptionResponse).SendResult();
                }
                catch (Exception ex)
                {
                    return ApiResponse<object>.Fail(ex.Message.ToString(), "250").SendResult();

                }

            }).WithTags("Nrx").WithName("SendPrescription").WithMetadata(new ApiLogAttribute()).WithApiVersionSet(versionSet).MapToApiVersion(1.0);
            //---------------------------  ارسال نسخه ارجاع ---------------------------------
            app.MapPost("api/v{version:apiVersion}/Nrx/SendRefPrescription", async (NrxReferralPresRequest Prescription, INrxService pNrxRepo, ILogger<Program> logger) =>
            {
                try
                {
                    string vStk = "";
                    var vPrescriptionResponse = await pNrxRepo.SendRefPrescription(Prescription, vStk);
                    return ApiResponse<NrxResponse<NrxReferralPrescResponse>>.Success(vPrescriptionResponse).SendResult();
                }
                catch (Exception ex)
                {
                    return ApiResponse<object>.Fail(ex.Message.ToString(), "250").SendResult();

                }

            }).WithTags("Nrx").WithName("SendRefPrescription").WithMetadata(new ApiLogAttribute()).WithApiVersionSet(versionSet).MapToApiVersion(1.0);

            //--------------------------- حذف نسخه ---------------------------------
            app.MapPost("api/v{version:apiVersion}/Nrx/DeletePrescription", async (NrxDeletePrescRequest Prescription, INrxService pNrxRepo, ILogger<Program> logger) =>
            {
                try
                {
                    string vStk = "";
                    var vDeleteResponse = await pNrxRepo.DeletePrescription(Prescription, vStk);
                    return ApiResponse<NrxResponse<object>>.Success(vDeleteResponse).SendResult();
                }
                catch (Exception ex)
                {
                    return ApiResponse<object>.Fail(ex.Message.ToString(), "250").SendResult();

                }

            }).WithTags("Nrx").WithName("DeletePrescription").WithMetadata(new ApiLogAttribute()).WithApiVersionSet(versionSet).MapToApiVersion(1.0);

            //--------------------------- ویرایش نسخه ---------------------------------
            app.MapPost("api/v{version:apiVersion}/Nrx/EditPrescription", async (NrxEditPrescRequest Prescription, INrxService pNrxRepo, ILogger<Program> logger) =>
            {
                try
                {
                    string vStk = "";
                    var vEditResponse = await pNrxRepo.EditPrescription(Prescription, vStk);
                    return ApiResponse<NrxResponse<NrxEditPrescResponse>>.Success(vEditResponse).SendResult();
                }
                catch (Exception ex)
                {
                    return ApiResponse<object>.Fail(ex.Message.ToString(), "250").SendResult();

                }

            }).WithTags("Nrx").WithName("EditPrescription").WithMetadata(new ApiLogAttribute()).WithApiVersionSet(versionSet).MapToApiVersion(1.0);

        }

    }
    }





