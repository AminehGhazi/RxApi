using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Application.Dto.Nrx
{
    public class CitizenSessionInfo
    {
        public bool IsCovered { get; set; }
        public int CoverageReferenceInternalOwnerId { get; set; }
        public int Age { get; set; }
        public string? BirthDate { get; set; }
        public int CountOfFamilyMember { get; set; }
        public string? Gender { get; set; }
        public string? GeoInfo { get; set; }
        public string? Name { get; set; }
        public string? LastName { get; set; }
        public string? LifeStatus { get; set; }
        public string? MemberImage { get; set; }
        public string? ProductName { get; set; }
        public string? RegistrationStatus { get; set; }
        public string? RelationType { get; set; }
        public string? ResponsibleFullName { get; set; }
        public string? ZipCode { get; set; }
        public string? AccountValidto { get; set; }
        public string? IssuerType { get; set; }
        public int ProductId { get; set; }
        public bool IsReferenceable { get; set; }
        public bool SetFamilyPhisician { get; set; }
        public JsonElement? FamilyPhysician { get; set; }
        public string? CellPhoneNumber { get; set; }
        public string? MaritalStatus { get; set; }
        public bool HasMark { get; set; }
        public List<SupplementaryInsuranceInfo> SupplementaryInsuranceInfo { get; set; } = new();
        public CitizenMessageInfo? Message { get; set; }
        public string? CitizenSessionId { get; set; }
    }

    public class SupplementaryInsuranceInfo
    {
        public string? Title { get; set; }
        public int InsuranceCode { get; set; }
        public int ActiveFrom { get; set; }
        public int ActiveTo { get; set; }
        public string? Description { get; set; }
    }

    public class CitizenMessageInfo
    {
        public List<JsonElement> InfoMessage { get; set; } = new();
        public List<NrxMessage> SnackMessage { get; set; } = new();
    }

    public class NrxMessage
    {
        public string? Type { get; set; }
        public string? Text { get; set; }
    }
}
