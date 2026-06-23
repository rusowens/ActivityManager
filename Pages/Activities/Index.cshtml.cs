using ActivityManager.Data;
using ActivityManager.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace ActivityManager.Pages.Activities;

public class IndexModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public IndexModel(ApplicationDbContext context)
    {
        _context = context;
    }

    public IList<Activity> Activities { get; set; } = new List<Activity>();

    public Dictionary<int, string> CategoryLookup { get; set; } = new();
    public Dictionary<int, string> ProgressLookup { get; set; } = new();
    public Dictionary<int, string> PriorityLookup { get; set; } = new();
    public Dictionary<int, string> EmployeeLookup { get; set; } = new();

    [BindProperty(SupportsGet = true)]
    public string SearchTerm { get; set; } = string.Empty;

    // ✅ Paging properties
    [BindProperty(SupportsGet = true)]
    public int PageNumber { get; set; } = 1;

    public int PageSize { get; set; } = 10;

    public int TotalCount { get; set; }

    public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);

    public async Task OnGetAsync()
    {
        await LoadActivitiesAsync();

        CategoryLookup = await _context.Categories
            .ToDictionaryAsync(x => x.CategoryNumber, x => x.Description);

        ProgressLookup = await _context.Progresses
            .ToDictionaryAsync(x => x.ProgressNumber, x => x.Description);

        PriorityLookup = await _context.Priorities
            .ToDictionaryAsync(x => x.PriorityNumber, x => x.Description);

        EmployeeLookup = await _context.Employees
            .ToDictionaryAsync(x => x.EmployeeId, x => x.Name);
    }

    private async Task LoadActivitiesAsync()
    {
        var query = _context.Activities.AsQueryable();

        if (!string.IsNullOrWhiteSpace(SearchTerm))
        {
            query = query.Where(a =>
                a.Title.Contains(SearchTerm) ||
                (a.Description != null && a.Description.Contains(SearchTerm)));
        }

        // ✅ Get total count BEFORE paging
        TotalCount = await query.CountAsync();

        // ✅ Apply paging
        Activities = await query
            .OrderByDescending(a => a.Id)
            .Skip((PageNumber - 1) * PageSize)
            .Take(PageSize)
            .ToListAsync();
    }
}