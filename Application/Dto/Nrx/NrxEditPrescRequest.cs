using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Dto.Nrx
{
    public class NrxEditPrescRequest
    {
        public string? CitizenSession { get; set; }
        public string? PrsItemId { get; set; }
        public List<EditPrescriptionSub> Subs { get; set; } = new();
        public string? RcpItemId { get; set; }
    }

    public class EditPrescriptionSub
    {
        public List<int> ReapetInfo { get; set; } = new();
        public string? Description { get; set; }
        public string? ReCheckCode { get; set; }
    }
}
