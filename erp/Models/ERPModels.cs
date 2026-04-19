using System.ComponentModel.DataAnnotations;

namespace erp.Models;

public class Customer
{
    public int Id { get; set; }

    [Required(ErrorMessage = "يرجى إدخال الاسم")]
    [Display(Name = "الاسم الكامل")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "يرجى إدخال البريد الإلكتروني")]
    [EmailAddress(ErrorMessage = "البريد الإلكتروني غير صالح")]
    [Display(Name = "البريد الإلكتروني")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "يرجى إدخال رقم الهاتف")]
    [Phone(ErrorMessage = "رقم الهاتف غير صالح")]
    [Display(Name = "رقم الهاتف")]
    public string Phone { get; set; } = string.Empty;

    [Required(ErrorMessage = "يرجى إدخال العنوان التفصيلي")]
    [Display(Name = "العنوان")]
    public string Address { get; set; } = string.Empty;
    
    // Auth & Verification
    public bool IsEmailVerified { get; set; } = false;
    public string? VerificationToken { get; set; }
    public string? VerificationCode { get; set; } // Numeric code

    [DataType(DataType.Password)]
    [Display(Name = "كلمة المرور")]
    public string? Password { get; set; }
    
    // Service Customization (JSON or Flag based)
    public string EnabledServices { get; set; } = "All"; // e.g. "Projects,Finance,Support"
}

public class Sale
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public Product? Product { get; set; }
    public int CustomerId { get; set; }
    public Customer? Customer { get; set; }
    public int Quantity { get; set; }
    public decimal TotalPrice { get; set; }
    public DateTime SaleDate { get; set; } = DateTime.Now;
}

public class InventoryMovement
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public Product? Product { get; set; }
    public string Type { get; set; } = "In"; // In or Out
    public int Quantity { get; set; }
    public DateTime MovementDate { get; set; } = DateTime.Now;
}

public class AppUser
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string Role { get; set; } = "Manager"; // Admin, Manager, etc.
}

public class Supplier
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
}

public class Purchase
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public Product? Product { get; set; }
    public int SupplierId { get; set; }
    public Supplier? Supplier { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal TotalPrice { get; set; }
    public DateTime PurchaseDate { get; set; } = DateTime.Now;
}

// ERP Inspired Modules
public class Project
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime StartDate { get; set; } = DateTime.Now;
    public DateTime? EndDate { get; set; }
    public string Status { get; set; } = "In Progress"; // Planning, In Progress, Completed
}

public class Expense
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string Category { get; set; } = "General";
    public DateTime Date { get; set; } = DateTime.Now;
}

public class Ticket
{
    public int Id { get; set; }
    public string Subject { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Priority { get; set; } = "Medium"; // Low, Medium, High
    public string Status { get; set; } = "Open"; // Open, Pending, Closed
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public int? CustomerId { get; set; }
    public Customer? Customer { get; set; }
}
