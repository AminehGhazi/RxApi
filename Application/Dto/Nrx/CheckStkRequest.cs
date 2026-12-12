using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Dto.Nrx
{
    //--------مدل درخواست بررسی اعتبار توکن------------------------
    public class CheckStkRequest
    {
        public string Stk { get; set; } = string.Empty;
    }
}
