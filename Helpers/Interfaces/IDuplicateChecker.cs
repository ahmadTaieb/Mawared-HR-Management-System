namespace Mawared.Helpers.Interfaces
{
    public interface IDuplicateChecker
    {
        Task<bool> IsDuplicateAsync<TEntity>(ICompanyNamedEntity entity)
            where TEntity : class, ICompanyNamedEntity;
    }
}
