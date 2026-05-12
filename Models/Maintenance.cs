using System.ComponentModel.DataAnnotations;

namespace VendingAPI.Models;

public class Maintenance
{
    [Key]
    public int MaintenanceID { get; set; }
    public int MachineID { get; set; }
    public DateTime MaintenanceDate { get; set; }
    public string Description { get; set; } = "";
    public string? Problems { get; set; }
    public string? PerformedBy { get; set; }
}