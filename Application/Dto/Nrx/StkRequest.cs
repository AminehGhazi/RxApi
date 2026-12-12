using Application.Dto.Nrx;
using Application.Interfaces.Nrx;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Application.Dto.Nrx
{
    //-----------------درخواست توکن امن کاربری ----------------------
    public class StkRequest
    {
        public string ClientAgentInfo { get; set; } = string.Empty;
    }
}
