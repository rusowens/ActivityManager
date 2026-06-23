using ActivityManager.Data;
using ActivityManager.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace ActivityManager.Pages.Lookups.Employee;

public class IndexModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public IndexModel(ApplicationDbContext context)
    {
        _context = context;
    }

    public IList<ActivityManager.Models.Employee> Items { get; set; } = new List<ActivityManager.Models.Employee>();

    public async Task OnGetAsync()
    {
        Items = await _context.Employees.OrderBy(x => x.Name).ToListAsync();
    }
}
