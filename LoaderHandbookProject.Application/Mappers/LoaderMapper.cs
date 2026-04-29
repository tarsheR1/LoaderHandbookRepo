using LoaderHandbookProject.Application.DTOs.Loader;
using LoaderHandbookProject.Domain.Entities;

namespace LoaderHandbookProject.Application.Mappers
{
    public static class LoaderMapper
    {
        public static LoaderDto ToDto(Loader loader)
        {
            if (loader == null)
                return null!;

            return new LoaderDto
            {
                Id = loader.Id,
                Brand = loader.Brand,
                Number = loader.Number,
                LoadCapacity = loader.LoadCapacity,
                IsActive = loader.IsActive,
                UpdatedTime = loader.UpdatedTime,
                UpdateBy = loader.UpdateBy
            };
        }

        public static IEnumerable<LoaderDto> ToDtoList(IEnumerable<Loader> loaders)
        {
            if (loaders == null)
                return new List<LoaderDto>();

            return loaders.Select(ToDto).ToList();
        }

        public static Loader ToEntity(CreateLoaderDto createDto)
        {
            return new Loader
            {
                Brand = createDto.Brand,
                Number = createDto.Number,
                LoadCapacity = createDto.LoadCapacity,
                IsActive = true,
                UpdatedTime = DateTime.UtcNow,
                UpdateBy = createDto.UpdateBy
            };
        }

        public static void UpdateEntity(Loader existingLoader, UpdateLoaderDto updateDto)
        {
            existingLoader.Brand = updateDto.Brand;
            existingLoader.Number = updateDto.Number;
            existingLoader.LoadCapacity = updateDto.LoadCapacity;
            existingLoader.UpdatedTime = DateTime.UtcNow;
            existingLoader.UpdateBy = updateDto.UpdateBy;
            existingLoader.IsActive = updateDto.IsActive;
        }
    }
}
