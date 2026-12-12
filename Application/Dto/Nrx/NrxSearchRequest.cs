using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Dto.Nrx
{
    public class NrxSearchRequest
    {
        public List<string> Types { get; set; } = new();
        public string Clause { get; set; } = string.Empty;
        public int Limit { get; set; }
    }
}
