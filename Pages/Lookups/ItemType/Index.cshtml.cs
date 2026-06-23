using ActivityManager.Data;
using ActivityManager.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace ActivityManager.Pages.Lookups.ItemType;

public class IndexModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public IndexModel(ApplicationDbContext context)
    {
        _context = context;
    }

    public IList<ActivityManager.Models.ItemType> Items { get; set; } = new List<ActivityManager.Models.ItemType>();

    public async Task OnGetAsync()
    {
        Items = await _context.ItemTypes.OrderBy(x => x.Description).ToListAsync();
    }
}
