namespace LoaderHandbookProject.Application.DTOs.Loader
{
    public class UpdateLoaderDto
    {
        public int Id { get; set; }
        public string Brand { get; set; } = string.Empty;
        public string Number { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public decimal LoadCapacity { get; set; }
        public string UpdateBy { get; set; } = string.Empty;
    }
}
