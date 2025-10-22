
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using OrderSystem.Data;
using OrderSystem.Models;

namespace OrderSystem.Pages.Orders;

public class CreateModel : PageModel
{
    private readonly AppDbContext _db;
    public CreateModel(AppDbContext db) => _db = db;

    public List<Partner> Partners { get; set; } = new();
    public List<Product> Products { get; set; } = new();
    public string? Error { get; set; }

    public async Task OnGet()
    {
        Partners = await _db.Partners.ToListAsync();
        Products = await _db.Products.ToListAsync();
    }

    public async Task<IActionResult> OnPost()
    {
        var partnerIdStr = Request.Form["partnerId"].ToString();
        if (!int.TryParse(partnerIdStr, out var partnerId))
        {
            Error = "Некорректный партнёр";
            await OnGet();
            return Page();
        }

        var products = await _db.Products.ToListAsync();
        var partnerPrices = await _db.PartnerProducts
            .Where(pp => pp.PartnerId == partnerId)
            .ToDictionaryAsync(pp => pp.ProductId, pp => pp.MinPrice);

        var items = new List<OrderItem>();
        decimal total = 0m;

        foreach (var prod in products)
        {
            var key = $"qty_{prod.Id}";
            var qtyStr = Request.Form[key].ToString();
            if (string.IsNullOrWhiteSpace(qtyStr)) continue;
            if (!int.TryParse(qtyStr, out var qty)) continue;
            if (qty <= 0) continue;

            var unitPrice = partnerPrices.TryGetValue(prod.Id, out var p) ? p : prod.BasePrice;
            if (unitPrice < 0) { Error = "Цена не может быть отрицательной"; break; }
            var line = Math.Round(unitPrice * qty, 2, MidpointRounding.AwayFromZero);
            total += line;

            items.Add(new OrderItem {
                ProductId = prod.Id,
                Quantity = qty,
                UnitPrice = Math.Round(unitPrice, 2, MidpointRounding.AwayFromZero),
                LineCost = line
            });
        }

        if (!string.IsNullOrEmpty(Error))
        {
            await OnGet();
            return Page();
        }

        if (items.Count == 0)
        {
            Error = "Добавьте хотя бы одну позицию с количеством > 0";
            await OnGet();
            return Page();
        }

        var order = new Order {
            PartnerId = partnerId,
            CreatedAt = DateTime.UtcNow,
            TotalCost = Math.Round(total, 2, MidpointRounding.AwayFromZero)
        };
        _db.Orders.Add(order);
        await _db.SaveChangesAsync();

        foreach (var it in items)
        {
            it.OrderId = order.Id;
            _db.OrderItems.Add(it);
        }
        await _db.SaveChangesAsync();

        return Redirect($"/Orders/Details?id={order.Id}");
    }
}
