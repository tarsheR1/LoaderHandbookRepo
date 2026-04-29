using LoaderHandbookProject.Application.DTOs.Loader;
using LoaderHandbookProject.Domain.Entities;

namespace LoaderHandbookProject.Application.Services.Interfaces
{
    public interface ILoaderService
    {
        Task<LoaderDto?> GetByIdAsync(int id);
        Task<IEnumerable<LoaderDto>> GetAllAsync();
        Task<LoaderDto?> GetByNumberAsync(string number);
        Task<IEnumerable<LoaderDto>> GetActiveLoadersAsync();
        Task<LoaderDto> CreateAsync(CreateLoaderDto createDto);
        Task<LoaderDto> UpdateAsync(UpdateLoaderDto updateDto);
        Task DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
    }
}
