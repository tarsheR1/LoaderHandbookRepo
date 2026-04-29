using LoaderHandbookProject.Application.DTOs.LoaderMalfunction;
using LoaderHandbookProject.Domain.Entities;

namespace LoaderHandbookProject.Application.Mappers
{
    public static class LoaderMalfunctionMapper
    {
        public static LoaderMalfunctionDto ToDto(LoaderMalfunctionReport malfunction, string loaderNumber)
        {
            if (malfunction == null)
                return null!;

            return new LoaderMalfunctionDto
            {
                Id = malfunction.Id,
                LoaderId = malfunction.LoaderId,
                LoaderNumber = loaderNumber,
                MalfunctionDescription = malfunction.MalfunctionDescription,
                ProblemStartTime = malfunction.ProblemStartTime,
                ProblemEndTime = malfunction.ProblemEndTime,
                Downtime = malfunction.Downtime
            };
        }

        public static IEnumerable<LoaderMalfunctionDto> ToDtoList(
            IEnumerable<LoaderMalfunctionReport> malfunctions,
            Func<int, string> getLoaderNumber)
        {
            if (malfunctions == null)
                return new List<LoaderMalfunctionDto>();

            return malfunctions.Select(m => ToDto(m, getLoaderNumber(m.LoaderId))).ToList();
        }

        public static LoaderMalfunctionReport ToEntity(CreateLoaderMalfunctionDto createDto)
        {
            return new LoaderMalfunctionReport
            {
                LoaderId = createDto.LoaderId,
                MalfunctionDescription = createDto.MalfunctionDescription,
                ProblemStartTime = createDto.ProblemStartTime,
                ProblemEndTime = null
            };
        }

        public static void ResolveEntity(LoaderMalfunctionReport malfunction, ResolveMalfunctionDto resolveDto)
        {
            malfunction.ProblemEndTime = resolveDto.ProblemEndTime;
        }
    }
}
