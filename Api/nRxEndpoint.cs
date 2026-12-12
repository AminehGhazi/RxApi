using Application.Interfaces;
using Microsoft.Extensions.Logging;
using Asp.Versioning.Conventions;
using Microsoft.AspNetCore.Mvc;
using psdAdapter.Extensions;
using Application.Interfaces.Nrx;
using Application.Dto.Nrx;
using System.Reflection.Metadata;
using Api.Attributes;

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
            //-------------------دریافت توکن ----------------------------
            app.MapPost("api/v{version:apiVersion}/Nrx/GetStk", async (INrxService pNrxRepo, IIniReader pIniReaderRepo,
                HttpContext context, ILogger <Program> logger) =>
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

            app.MapPost("api/v{version:apiVersion}/Nrx/GetStk", async (INrxService pNrxRepo, IIniReader pIniReaderRepo,
                 HttpContext context, ILogger<Program> logger) =>
            {
                try
                {
                    var vSdkRequest = new StkRequest { ClientAgentInfo = "" };
                    var vSdkObject = await pNrxRepo.GetStkAsync(vSdkRequest);

                    return ApiResponse<NrxResponse<StkInfo>?>.Success(vSdkObject).SendResult();
                }
                catch (Exception ex)
                {
                    var vObj = ApiResponse<object>.Fail(ex.Message.ToString(), "250");
                    return ApiResponse<object>.Fail(ex.Message.ToString(), "250").SendResult();
                    //return Results.Json(vObj, statusCode: 502);
                }

            }).WithTags("Nrx").WithName("GetStk").WithMetadata(new ApiLogAttribute()).WithApiVersionSet(versionSet).MapToApiVersion(1.0);

        }

    }

    }





