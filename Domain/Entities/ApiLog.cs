using psdAdapter.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class ApiLog
    {
        [TableColumn("LOG_ID")]
        public int LogId { get; set; }
        [TableColumn("USER_ID")]
        public long  UserId{ get; set; }
        [TableColumn("LOG_DATE")]
        public string? LogDate { get; set; }
        [TableColumn("LOG_TIME")]
        public int? LogTime { get; set; }
        [TableColumn("APP_ID")]
        public int? AppId { get; set; }
        [TableColumn("ACTION_ID")]
        public int? ActionId { get; set; }
        [TableColumn("STATUS_ID")]
        public int? StatusId { get; set; }
        [TableColumn("CLIENT")]
        public string? Client { get; set; }
        public string? Path { get; set; }
        public string? Method { get; set; }
        public string? RequestBody { get; set; }
        public string? QueryString { get; set; }
        public string? ResponseBody { get; set; }
        [TableColumn("LOG_EXP")]
        public string LogExp
        {
            get { return $"[path={Path}][param={QueryString}][requestBody={RequestBody}][statusCode={StatusCode}][err={ErrorText}]"; }
        }
        public string? User { get; set; }
        public int StatusCode { get; set; }
        public string ErrorText { get; set; }
        public long Duration { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
