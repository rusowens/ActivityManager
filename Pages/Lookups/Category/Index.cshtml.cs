using ActivityManager.Data;
using ActivityManager.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace ActivityManager.Pages.Lookups.Category;

public class IndexModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public IndexModel(ApplicationDbContext context)
    {
        _context = context;
    }

    public IList<ActivityManager.Models.Category> Items { get; set; } = new List<ActivityManager.Models.Category>();

    public async Task OnGetAsync()
    {
        Items = await _context.Categories.OrderBy(x => x.Description).ToListAsync();
    }
}
