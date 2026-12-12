using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Dto.Nrx
{
    public class NrxEditPrescResponse
    {
        public string? TrackingCode { get; set; }
        public string? TrckItemId { get; set; }
        public NrxMessage? Message { get; set; }
    }

  
}
