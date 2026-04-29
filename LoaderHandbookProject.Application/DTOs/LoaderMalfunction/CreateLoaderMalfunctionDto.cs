namespace LoaderHandbookProject.Application.DTOs.LoaderMalfunction
{
    public class CreateLoaderMalfunctionDto
    {
        public int LoaderId { get; set; }
        public string MalfunctionDescription { get; set; } = string.Empty;
        public DateTime ProblemStartTime { get; set; }
    }
}
