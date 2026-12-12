using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Dto.Nrx
{
    public class NrxSearchItem
    {
        //-------------------use for drug and services search Items , nullable properties is used for drugs---------------------
        public string FullName { get; set; } = string.Empty;
        public string NationalNumber { get; set; } = string.Empty;
        public string? GenericCode { get; set; }
        public string? InterfaceName { get; set; }
        public string? Description { get; set; }
        public int NORepeat { get; set; }
        public int? ReferenceCount { get; set; }
        public bool IsCovered { get; set; }
        public string? Shape { get; set; }
        public string SrchItemId { get; set; } = string.Empty;
    }
}
