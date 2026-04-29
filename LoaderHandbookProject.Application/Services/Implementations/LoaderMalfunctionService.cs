using LoaderHandbookProject.Application.DTOs.LoaderMalfunction;
using LoaderHandbookProject.Application.Mappers;
using LoaderHandbookProject.Application.Services.Interfaces;
using LoaderHandbookProject.Domain.Entities;
using LoaderHandbookProject.Domain.Interfaces;

namespace LoaderHandbookProject.Application.Services.Implementations
{
    public class LoaderMalfunctionService : ILoaderMalfunctionService
    {
        private readonly ILoaderMalfunctionRepository _repository;
        private readonly ILoaderRepository _loaderRepository;

        public LoaderMalfunctionService(
            ILoaderMalfunctionRepository repository,
            ILoaderRepository loaderRepository)
        {
            _repository = repository;
            _loaderRepository = loaderRepository;
        }

        public async Task<LoaderMalfunctionDto?> GetByIdAsync(int id)
        {
            var malfunction = await _repository.GetByIdAsync(id);
            if (malfunction == null)
                return null;

            var loader = await _loaderRepository.GetByIdAsync(malfunction.LoaderId);
            return LoaderMalfunctionMapper.ToDto(malfunction, loader?.Number ?? string.Empty);
        }

        public async Task<IEnumerable<LoaderMalfunctionDto>> GetAllAsync()
        {
            var malfunctions = await _repository.GetAllAsync();
            return await MapToDtos(malfunctions);
        }

        public async Task<IEnumerable<LoaderMalfunctionDto>> GetByLoaderIdAsync(int loaderId)
        {
            var all = await _repository.GetAllAsync();
            var malfunctions = all.Where(m => m.LoaderId == loaderId);
            return await MapToDtos(malfunctions);
        }

        public async Task<IEnumerable<LoaderMalfunctionDto>> GetActiveMalfunctionsAsync()
        {
            var all = await _repository.GetAllAsync();
            var malfunctions = all.Where(m => m.ProblemEndTime == null);
            return await MapToDtos(malfunctions);
        }

        public async Task<LoaderMalfunctionDto> CreateAsync(CreateLoaderMalfunctionDto createDto)
        {
            var malfunction = LoaderMalfunctionMapper.ToEntity(createDto);
            await _repository.AddAsync(malfunction);

            var loader = await _loaderRepository.GetByIdAsync(malfunction.LoaderId);
            return LoaderMalfunctionMapper.ToDto(malfunction, loader?.Number ?? string.Empty);
        }

        public async Task<LoaderMalfunctionDto> ResolveAsync(ResolveMalfunctionDto resolveDto)
        {
            var malfunction = await _repository.GetByIdAsync(resolveDto.Id);
            if (malfunction == null)
                throw new Exception($"Неисправность с id {resolveDto.Id} не найдена");

            LoaderMalfunctionMapper.ResolveEntity(malfunction, resolveDto);
            await _repository.UpdateAsync(malfunction);

            var loader = await _loaderRepository.GetByIdAsync(malfunction.LoaderId);
            return LoaderMalfunctionMapper.ToDto(malfunction, loader?.Number ?? string.Empty);
        }

        public async Task DeleteAsync(int id)
        {
            await _repository.DeleteAsync(id);
        }

        private async Task<IEnumerable<LoaderMalfunctionDto>> MapToDtos(IEnumerable<LoaderMalfunctionReport> malfunctions)
        {
            var dtos = new List<LoaderMalfunctionDto>();

            foreach (var malfunction in malfunctions)
            {
                var loader = await _loaderRepository.GetByIdAsync(malfunction.LoaderId);
                var dto = LoaderMalfunctionMapper.ToDto(malfunction, loader?.Number ?? string.Empty);
                dtos.Add(dto);
            }

            return dtos;
        }
    }
}
