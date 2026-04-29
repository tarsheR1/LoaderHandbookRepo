using LoaderHandbookProject.Application.DTOs.Loader;
using LoaderHandbookProject.Application.Mappers;
using LoaderHandbookProject.Application.Services.Interfaces;
using LoaderHandbookProject.Domain.Interfaces;

namespace LoaderHandbookProject.Application.Services.Implementations
{
    public class LoaderService : ILoaderService
    {
        private readonly ILoaderRepository _repository;

        public LoaderService(ILoaderRepository repository)
        {
            _repository = repository;
        }

        public async Task<LoaderDto?> GetByIdAsync(int id)
        {
            var loader = await _repository.GetByIdAsync(id);
            return LoaderMapper.ToDto(loader);
        }

        public async Task<IEnumerable<LoaderDto>> GetAllAsync()
        {
            var loaders = await _repository.GetAllAsync();
            return LoaderMapper.ToDtoList(loaders);
        }

        public async Task<LoaderDto?> GetByNumberAsync(string number)
        {
            var loader = await _repository.GetByNumberAsync(number);
            return LoaderMapper.ToDto(loader);
        }

        public async Task<IEnumerable<LoaderDto>> GetActiveLoadersAsync()
        {
            var all = await _repository.GetAllAsync();
            var activeLoaders = all.Where(l => l.IsActive);
            return LoaderMapper.ToDtoList(activeLoaders);
        }

        public async Task<LoaderDto> CreateAsync(CreateLoaderDto createDto)
        {
            var existing = await _repository.GetByNumberAsync(createDto.Number);
            if (existing != null)
                throw new Exception($"Погрузчик с номером {createDto.Number} уже существует");

            var loader = LoaderMapper.ToEntity(createDto);
            await _repository.AddAsync(loader);
            return LoaderMapper.ToDto(loader);
        }

        public async Task<LoaderDto> UpdateAsync(UpdateLoaderDto updateDto)
        {
            var existingLoader = await _repository.GetByIdAsync(updateDto.Id);
            if (existingLoader == null)
                throw new Exception($"Погрузчик с id {updateDto.Id} не найден");

            var existingByNumber = await _repository.GetByNumberAsync(updateDto.Number);
            if (existingByNumber != null && existingByNumber.Id != updateDto.Id)
                throw new Exception($"Погрузчик с номером {updateDto.Number} уже существует");

            LoaderMapper.UpdateEntity(existingLoader, updateDto);
            await _repository.UpdateAsync(existingLoader);
            return LoaderMapper.ToDto(existingLoader);
        }

        public async Task DeleteAsync(int id)
        {
            var loader = await _repository.GetByIdAsync(id);
            if (loader == null)
                throw new Exception($"Погрузчик с id {id} не найден");

            loader.IsActive = false;
            loader.UpdatedTime = DateTime.Now;
            await _repository.UpdateAsync(loader);
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _repository.ExistsAsync(id);
        }
    }
}
