using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Dto.Nrx
{


    public class NrxRequestHeaders
    {
        public bool IncludeAuthHeaders { get; set; } = true;

        public string? Stk { get; set; }

        public string? RealIp { get; set; }

        public IDictionary<string, string>? CustomHeaders { get; set; }
    }


}
