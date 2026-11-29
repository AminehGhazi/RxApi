using Application.Interfaces;
using Domain.Entities;
using Microsoft.AspNetCore.Http;
using psdAdapter.Interfaces.Core;
using psdAdapter.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrustructure.Services
{
    public class ApiLogService : IApiLogService
    {
        private readonly INewRepositoryMapper _repositoryMapper;
        private readonly IDataAccess _dataAccessContext;
        private readonly IAttachment _attachment;
        private readonly IHttpContextAccessor _httpContext;
        public ApiLogService(INewRepositoryMapper repositoryMapper, IDataAccess dataAccessContext,
  IAttachment attachment, IHttpContextAccessor httpContext)
        {
            _repositoryMapper = repositoryMapper;
            _dataAccessContext = dataAccessContext;
            _attachment = attachment;
            _httpContext = httpContext;
        }
        public int SaveLog(ApiLog log)
        {
            log.LogDate = _dataAccessContext.PsdWebUtility.clsClass.d.fFNow();
            log.LogTime = Convert.ToInt32(_dataAccessContext.PsdWebUtility.clsClass.t.fNowTimeTotalMinutes());
            log.LogId = Convert.ToInt32(_dataAccessContext.GetNewId("tbl_app_log", "log_id", ""));
            log.UserId =_repositoryMapper.UserId ;
            return _repositoryMapper.SaveToDataBase<ApiLog>(log, "tbl_app_log", "log_id", "");
        }
      
    }
}
