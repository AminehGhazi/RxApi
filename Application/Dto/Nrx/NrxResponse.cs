using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Dto.Nrx
{

    public class NrxResponse<TInfo>
    {
        public int ResCode { get; set; }

        public string? ResMessage { get; set; }

        public TInfo? Info { get; set; }

        public string? Type { get; set; }

        public bool IsSuccess => ResCode == 1;
    }

}
