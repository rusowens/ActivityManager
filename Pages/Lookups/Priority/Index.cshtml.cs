using ActivityManager.Data;
using ActivityManager.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace ActivityManager.Pages.Lookups.Priority;

public class IndexModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public IndexModel(ApplicationDbContext context)
    {
        _context = context;
    }

    public IList<ActivityManager.Models.Priority> Items { get; set; } = new List<ActivityManager.Models.Priority>();

    public async Task OnGetAsync()
    {
        Items = await _context.Priorities.OrderBy(x => x.Description).ToListAsync();
    }
}
