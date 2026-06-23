using ActivityManager.Data;
using ActivityManager.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace ActivityManager.Pages.Lookups.ImoArea;

public class IndexModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public IndexModel(ApplicationDbContext context)
    {
        _context = context;
    }

    public IList<ActivityManager.Models.ImoArea> Items { get; set; } = new List<ActivityManager.Models.ImoArea>();

    public async Task OnGetAsync()
    {
        Items = await _context.ImoAreas.OrderBy(x => x.Description).ToListAsync();
    }
}
