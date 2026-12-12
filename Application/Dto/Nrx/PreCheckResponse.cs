using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Dto.Nrx
{
    public class PreCheckResponse
    {
        public string ReCheckCode { get; set; } = string.Empty;
        public string MaxCoveredCount { get; set; } = string.Empty;
        public PriceInfo? Price { get; set; }
        public List<object> BorkenRules { get; set; } = new();
        public List<string> ResultMessage { get; set; } = new();
        public List<string> InfoMessage { get; set; } = new();
        public bool IsAllowed { get; set; }
    }

    public class PriceInfo
    {
        public ShortCalculated? ShortCalculated { get; set; }
        public int ResultCode { get; set; }
        public string ResultMessage { get; set; } = string.Empty;
        public int MaxCoveredCount { get; set; }
        public int MaxPrefExchangeCoveredCount { get; set; }
    }

    public class ShortCalculated
    {
        public decimal Total { get; set; }
        public decimal IhioBasePrice { get; set; }
        public decimal OrgAmount { get; set; }
        public decimal PrefExchangePart { get; set; }
        public decimal SupportShareAmount { get; set; }
        public decimal InsuredAmount { get; set; }
    }
}
