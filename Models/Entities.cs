
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OrderSystem.Models;

public class Partner
{
    public int Id { get; set; }
    [Required] public string PartnerType { get; set; } = "Юридический";
    [Required] public string Name { get; set; } = default!;
    public string? LegalAddress { get; set; }
    public string? Phone { get; set; }
    public int Rating { get; set; }
    public List<Order> Orders { get; set; } = new();
    public List<PartnerProduct> PartnerProducts { get; set; } = new();
}

public class Product
{
    public int Id { get; set; }
    [Required] public string Name { get; set; } = default!;
    public string Unit { get; set; } = "шт";
    [Column(TypeName = "decimal(10,2)")]
    public decimal BasePrice { get; set; }
    public List<OrderItem> OrderItems { get; set; } = new();
    public List<PartnerProduct> PartnerProducts { get; set; } = new();
}

public class PartnerProduct
{
    public int PartnerId { get; set; }
    public Partner Partner { get; set; } = default!;
    public int ProductId { get; set; }
    public Product Product { get; set; } = default!;
    [Column(TypeName = "decimal(10,2)")]
    public decimal MinPrice { get; set; }
}

public class Order
{
    public int Id { get; set; }
    public int PartnerId { get; set; }
    public Partner Partner { get; set; } = default!;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    [Column(TypeName = "decimal(12,2)")]
    public decimal TotalCost { get; set; }
    public List<OrderItem> Items { get; set; } = new();
}

public class OrderItem
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public Order Order { get; set; } = default!;
    public int ProductId { get; set; }
    public Product Product { get; set; } = default!;
    public int Quantity { get; set; }
    [Column(TypeName = "decimal(10,2)")]
    public decimal UnitPrice { get; set; }
    [Column(TypeName = "decimal(12,2)")]
    public decimal LineCost { get; set; }
}
