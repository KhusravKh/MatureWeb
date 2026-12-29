using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Northwind.EntityModels;

public class Shipper
{
    [Key]
    [Display(Name = "Shipper ID")] // Used by the Label Tag Helper.
    public int ShipperId { get; set; }

    [StringLength(40)]
    [Display(Name = "Company Name")] // Used by the Label Tag Helper.
    public string CompanyName { get; set; } = null!;

    [StringLength(24)]
    public string? Phone { get; set; }

    [InverseProperty("ShipViaNavigation")]
    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
