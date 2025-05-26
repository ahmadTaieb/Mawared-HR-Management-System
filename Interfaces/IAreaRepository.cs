using Mawared.Entities;
using System.Threading.Tasks;
using System;

namespace Mawared.Interfaces
{
    public interface IAreaRepository
    {
        Task<Guid> CreateArea(Area area);

        Task<Guid?> CheckAreaIfExists(string country, string region, string city, string? addressAr, string? addressEn);
        Task<Area?> GetAreaByIdAsync(Guid Id);
    }
}
