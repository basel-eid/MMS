namespace Meter_Management_System_UI_.Models.ViewModel
{
    public class MeterReadViewModel
    {
        public int Id { get; set; }
        public string SerialNumber { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }
        public string? AssignedToUserName { get; set; }
        public string GetStatusClass() => Status switch
        {
            "OnStock" => "bg-info",
            "AssignedToAgent" => "bg-primary",
            "InstalledAtCustomer" => "bg-success",
            _ => "bg-secondary"
        };
    }
}
