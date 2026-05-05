namespace Meter_Management_System.Dtos.MeterDTOs
{
    public class PaginatedResult<T>
    {
        public IEnumerable<T> Items { get; set; } 
        public int TotalCount { get; set; }        
        public int PageNumber { get; set; }        
        public int TotalPages { get; set; }
    }
}
