namespace Mawared.Helpers.Interfaces
{
    public interface ICompanyNamedEntity
    {
        Guid CompanyId { get; }
        string NameAr { get; }
        string NameEn { get; }
    }

}
