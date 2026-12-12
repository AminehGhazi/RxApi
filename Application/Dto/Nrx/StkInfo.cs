using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Dto.Nrx
{
    //------پاسخ دریافت توکن امن کاربری --------------------------------
    public class StkInfo
    {
        public string Stk { get; set; } = string.Empty;
        public string RedirectUrl { get; set; } = string.Empty;
        public string LogOutUrl { get; set; } = string.Empty;
    }
}
