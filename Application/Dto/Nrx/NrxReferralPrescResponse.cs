using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Dto.Nrx
{
    public class NrxReferralPrescResponse
    {
        public string TrackingCode { get; set; } = string.Empty;

        public string TrckItemId { get; set; } = string.Empty;

        public List<PrescriptionMessage> Message { get; set; } = new();
    }

   
}
