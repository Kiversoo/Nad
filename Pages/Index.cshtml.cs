
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using OrderSystem.Data;
using OrderSystem.Models;

public class IndexModel : PageModel
{
    private readonly AppDbContext _db;
    public IndexModel(AppDbContext db) => _db = db;
    public List<Order> Orders { get; set; } = new();
    public async Task OnGet()
    {
        Orders = await _db.Orders
            .Include(o => o.Partner)
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync();
    }
}
