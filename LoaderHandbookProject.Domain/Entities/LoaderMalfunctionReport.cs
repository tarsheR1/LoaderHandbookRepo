namespace LoaderHandbookProject.Domain.Entities
{
    public class LoaderMalfunctionReport
    {
        public int Id { get; set; }
        public int LoaderId { get; set; }
        public string MalfunctionDescription {  get; set; }
        public DateTime ProblemStartTime { get; set; }     
        public DateTime? ProblemEndTime { get; set; }

        public string Downtime
        {
            get
            {
                DateTime end = ProblemEndTime ?? DateTime.Now;
                TimeSpan diff = end - ProblemStartTime;
                int hours = (int)diff.TotalHours;
                int minutes = diff.Minutes;
                return $"{hours}ч {minutes}мин";
            }
        }
    }
}
