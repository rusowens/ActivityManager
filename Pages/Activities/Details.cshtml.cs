using ActivityManager.Data;
using ActivityManager.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace ActivityManager.Pages.Activities;

public class DetailsModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public DetailsModel(ApplicationDbContext context)
    {
        _context = context;
    }

    public Activity Activity { get; set; } = new();
    public string CategoryName { get; set; } = string.Empty;
    public string ProgressName { get; set; } = string.Empty;
    public string PriorityName { get; set; } = string.Empty;
    public string ItemTypeName { get; set; } = string.Empty;
    public string ImoAreaName { get; set; } = string.Empty;
    public string ImoContactName { get; set; } = string.Empty;
    public List<string> AssignedNames { get; set; } = new();
    public List<string> StakeholderNames { get; set; } = new();
    public List<string> Tasks { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(int id)
    {
        Activity = await _context.Activities.FindAsync(id);
        if (Activity == null)
        {
            return NotFound();
        }

        CategoryName = await _context.Categories
            .Where(x => x.CategoryNumber == Activity.CategoryId)
            .Select(x => x.Description)
            .FirstOrDefaultAsync() ?? string.Empty;

        ProgressName = await _context.Progresses
            .Where(x => x.ProgressNumber == Activity.ProgressId)
            .Select(x => x.Description)
            .FirstOrDefaultAsync() ?? string.Empty;

        PriorityName = await _context.Priorities
            .Where(x => x.PriorityNumber == Activity.PriorityId)
            .Select(x => x.Description)
            .FirstOrDefaultAsync() ?? string.Empty;

        ItemTypeName = await _context.ItemTypes
            .Where(x => x.ItemTypeNumber == Activity.ItemType)
            .Select(x => x.Description)
            .FirstOrDefaultAsync() ?? string.Empty;

        ImoAreaName = await _context.ImoAreas
            .Where(x => x.ImoAreaNumber == Activity.ImoArea)
            .Select(x => x.Description)
            .FirstOrDefaultAsync() ?? string.Empty;

        ImoContactName = await _context.Employees
            .Where(x => x.EmployeeId == Activity.ImoContact)
            .Select(x => x.Name)
            .FirstOrDefaultAsync() ?? string.Empty;

        AssignedNames = await _context.AssignedTo
            .Where(x => x.ActivityId == Activity.Id)
            .Join(_context.Employees,
                a => a.EmployeeId,
                e => e.EmployeeId,
                (a, e) => e.Name)
            .ToListAsync();

        StakeholderNames = await _context.KeyStakeholders
            .Where(x => x.ActivityId == Activity.Id)
            .Join(_context.Employees,
                k => k.EmployeeId,
                e => e.EmployeeId,
                (k, e) => e.Name)
            .ToListAsync();

        Tasks = await _context.ActivityTasks
            .Where(t => t.ActivityId == Activity.Id)
            .Select(t => t.Task ?? string.Empty)
            .ToListAsync();

        return Page();
    }
}