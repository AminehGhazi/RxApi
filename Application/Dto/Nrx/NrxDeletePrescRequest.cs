using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Dto.Nrx
{
    public class NrxDeletePrescRequest
    {
        public string CitizenSession { get; set; } = string.Empty;
        public string PrsItemId { get; set; } = string.Empty;
    }
}
