namespace LoaderHandbookProject.Domain.Entities
{
    public class Loader
    {
        public int Id { get; set; } 
        public string Brand { get; set; }
        public string Number { get; set; }
        public decimal LoadCapacity { get; set; }
        public bool IsActive { get; set; } = true;

        public DateTime UpdatedTime { get; set; }
        public string UpdateBy {  get; set; }
    }
}
