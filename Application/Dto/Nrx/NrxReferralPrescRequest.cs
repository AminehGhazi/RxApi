using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Dto.Nrx
{
    public class NrxReferralPresRequest
    {
        public string CitizenSession { get; set; } = string.Empty;

        public List<string> Subs { get; set; } = new();

        public string VisitDecription { get; set; } = string.Empty;

        public string SkipVisit { get; set; } = string.Empty;

        public string RcpItemIs { get; set; } = string.Empty;
    }
}
