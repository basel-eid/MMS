namespace Meter_Management_System_UI_.Models.ViewModel
{
    public class MeterIndexViewModel
    {
        public List<MeterReadViewModel> Items { get; set; } = new();
        public int TotalCount { get; set; }
        public int PageNumber { get; set; }
        public int TotalPages { get; set; }
        public bool HasPreviousPage => PageNumber > 1;
        public bool HasNextPage => PageNumber < TotalPages;
    }
}
