using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Dto.Nrx
{
    public class NrxPrescriptionRequest
    {
        public string CitizenSession { get; set; } = string.Empty;

        public bool SkipVisit { get; set; }

        public string VisitDescrption { get; set; } = string.Empty;

        public string RcpItemId { get; set; } = string.Empty;

        public List<PrescriptionSubItem> Subs { get; set; } = new();
    }

    public class PrescriptionSubItem
    {
        public string Description { get; set; } = string.Empty;

        public string ReCheckCode { get; set; } = string.Empty;

        public List<int> RepetInfo { get; set; } = new();
    }
}
