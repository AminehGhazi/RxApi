using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Dto.Nrx
{
    public class PreCheckRequest
    {
        public string CitizenSession { get; set; } = string.Empty;
        public string ItemId { get; set; } = string.Empty;
        public List<string> Subs { get; set; } = new();
        public int Count { get; set; }
        public int Interval { get; set; }
        public int Each { get; set; }
        public string Route { get; set; } = string.Empty;
        public string Method { get; set; } = string.Empty;
        public string Desc { get; set; } = string.Empty;
        public List<BulkItem> Bulk { get; set; } = new();
    }

    public class BulkItem
    {
        public string Name { get; set; } = string.Empty;
        public string Id { get; set; } = string.Empty;
    }
}
