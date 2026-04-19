using System.ComponentModel.DataAnnotations.Schema;

namespace erp.Models;

public class Employee
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Position { get; set; } = string.Empty;
    public decimal Salary { get; set; }
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public DateTime HireDate { get; set; } = DateTime.Now;

    // Login fields (for creation form only, not mapped to Employees table)
    [NotMapped]
    public string? Username { get; set; }
    
    [NotMapped]
    public string? Password { get; set; }
    
    [NotMapped]
    public string? Role { get; set; } = "Worker";
}
