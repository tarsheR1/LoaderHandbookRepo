namespace LoaderHandbookProject.Application.DTOs.Loader
{
    public class LoaderDto
    {
        public int Id { get; set; }
        public string Brand { get; set; } = string.Empty;
        public string Number { get; set; } = string.Empty;
        public decimal LoadCapacity { get; set; }
        public bool IsActive { get; set; }
        public DateTime UpdatedTime { get; set; }
        public string UpdateBy { get; set; } = string.Empty;
    }
}
