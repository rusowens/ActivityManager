using ActivityManager.Data;
using ActivityManager.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace ActivityManager.Pages.Lookups.Progress;

public class IndexModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public IndexModel(ApplicationDbContext context)
    {
        _context = context;
    }

    public IList<ActivityManager.Models.Progress> Items { get; set; } = new List<ActivityManager.Models.Progress>();

    public async Task OnGetAsync()
    {
        Items = await _context.Progresses.OrderBy(x => x.Description).ToListAsync();
    }
}
