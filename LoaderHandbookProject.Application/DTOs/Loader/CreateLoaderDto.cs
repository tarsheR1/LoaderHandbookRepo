namespace LoaderHandbookProject.Application.DTOs.Loader
{
    public class CreateLoaderDto
    {
        public string Brand { get; set; } = string.Empty;
        public string Number { get; set; } = string.Empty;
        public decimal LoadCapacity { get; set; }
        public string UpdateBy { get; set; } = string.Empty;
    }
}
