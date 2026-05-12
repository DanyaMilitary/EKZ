using System.ComponentModel.DataAnnotations;

namespace VendingAPI.Models;

public class User
{
    [Key]
    public int UserID { get; set; }
    public string Login { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public string FullName { get; set; } = "";
    public string Role { get; set; } = "";
}