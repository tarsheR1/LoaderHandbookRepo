namespace LoaderHandbookProject.Application.DTOs.LoaderMalfunction
{
    public class LoaderMalfunctionDto
    {
        public int Id { get; set; }
        public int LoaderId { get; set; }
        public string LoaderNumber { get; set; } = string.Empty;
        public string MalfunctionDescription { get; set; } = string.Empty;
        public DateTime ProblemStartTime { get; set; }
        public DateTime? ProblemEndTime { get; set; }
        public string Downtime { get; set; } = string.Empty;
    }
}
