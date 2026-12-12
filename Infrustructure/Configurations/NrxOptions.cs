using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrustructure.Configurations
{

    public class NrxOptions
    {
        public string BaseUrl { get; set; } = "http://test.ihio.gov.ir:80/nrxcs-auth/nauth/v1/services";

        public string TId { get; set; } = "1T1Q8";

        public string UserName { get; set; } = "test_ihio_PooyaSamaneh";

        public string Password { get; set; } = "PooyaSamaneh@99";

        public string RealIp { get; set; } = "5.236.93.30";

        public string DailyKeyEndpoint { get; set; } = "00/tkey/get";

        public string StkEndpoint { get; set; } ="/nrxcs-auth/nauth/v1/services/01/stk/get";

        public string CheckStkEndpoint { get; set; } = string.Empty;

        public string CitizenSessionEndpoint { get; set; } = string.Empty;

    }

}
