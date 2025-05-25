using Mawared.Entities;

namespace Mawared.DTOs.Employee.Organization
{
    public class EmployeeOrganizationInfoDto
    {
        public DateTime Created { get; set; }
        public string JobTitle { get; set; }
        public string Department { get; set; }
        public string BusinessUnit { get; set; }
        public string Group {  get; set; }
        public string LineManager { get; set; }
        public string Location { get; set; }
        public string EmploymentType { get; set; }
        public string IqamaProfession { get; set; }
        public string Grade { get; set; }
        public List<Contract> Contracts { get; set; }
         
    }
}
