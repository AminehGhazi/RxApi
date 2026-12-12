using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Application.Dto.Nrx
{
    //-------پاسخ  درخواست بررسی اعتبار توکن
    public class CheckStkInfo
    {
        public NrxUserInfo UserInfo { get; set; } = new();
    }

    public class NrxUserInfo
    {
        public List<string> AccessNodes { get; set; } = new();
        public List<JsonElement> Licences { get; set; } = new();
        public string? FullName { get; set; }
        public string? Gender { get; set; }
        public string? PartnerName { get; set; }
        public string? PartnerNN { get; set; }
        public List<JsonElement> NotSeenBillStat { get; set; } = new();
        public List<string> OrderableServiceList { get; set; } = new();
        public List<string> DeliverableServiceList { get; set; } = new();
        public JsonElement? CPartyType { get; set; }
    }
}
