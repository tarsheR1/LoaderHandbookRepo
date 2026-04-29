using LoaderHandbookProject.Application.DTOs.LoaderMalfunction;

namespace LoaderHandbookProject.Application.Services.Interfaces
{
    public interface ILoaderMalfunctionService
    {
        Task<LoaderMalfunctionDto?> GetByIdAsync(int id);
        Task<IEnumerable<LoaderMalfunctionDto>> GetAllAsync();
        Task<IEnumerable<LoaderMalfunctionDto>> GetByLoaderIdAsync(int loaderId);
        Task<IEnumerable<LoaderMalfunctionDto>> GetActiveMalfunctionsAsync();
        Task<LoaderMalfunctionDto> CreateAsync(CreateLoaderMalfunctionDto createDto);
        Task<LoaderMalfunctionDto> ResolveAsync(ResolveMalfunctionDto resolveDto);
        Task DeleteAsync(int id);
    }
}
