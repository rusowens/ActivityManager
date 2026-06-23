using ActivityManager.Data;
using ActivityManager.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ActivityManager.Pages.Activities;

public class EditModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public EditModel(ApplicationDbContext context)
    {
        _context = context;
    }

    [BindProperty]
    public Activity Activity { get; set; } = new();

    [BindProperty]
    public List<string> TaskTexts { get; set; } = new();

    [BindProperty]
    public List<int> SelectedAssignedEmployeeIds { get; set; } = new();

    [BindProperty]
    public List<int> SelectedStakeholderIds { get; set; } = new();

    /* ✅ NEW: For loading tasks on edit */
    public List<ActivityTask> ExistingTasks { get; set; } = new();

    public SelectList CategoryOptions { get; set; } = new(new List<SelectListItem>());
    public SelectList ProgressOptions { get; set; } = new(new List<SelectListItem>());
    public SelectList PriorityOptions { get; set; } = new(new List<SelectListItem>());
    public SelectList ItemTypeOptions { get; set; } = new(new List<SelectListItem>());
    public SelectList ImoAreaOptions { get; set; } = new(new List<SelectListItem>());
    public SelectList EmployeeOptions { get; set; } = new(new List<SelectListItem>());

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        await LoadLookups();

        if (id.HasValue)
        {
            Activity = await _context.Activities.FindAsync(id.Value) ?? new Activity();

            SelectedAssignedEmployeeIds = await _context.AssignedTo
                .Where(x => x.ActivityId == id.Value)
                .Select(x => x.EmployeeId)
                .ToListAsync();

            SelectedStakeholderIds = await _context.KeyStakeholders
                .Where(x => x.ActivityId == id.Value)
                .Select(x => x.EmployeeId)
                .ToListAsync();

            /* ✅ LOAD TASKS */
            ExistingTasks = await _context.ActivityTasks
                .Where(t => t.ActivityId == id.Value)
                .ToListAsync();
        }

        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            await LoadLookups();
            return Page();
        }

        if (Activity.Id == 0)
        {
            var nextId = await _context.Activities.MaxAsync(a => (int?)a.Id) ?? 0;
            Activity.Id = nextId + 1;

            _context.Activities.Add(Activity);
            await _context.SaveChangesAsync();
        }
        else
        {
            _context.Activities.Update(Activity);
            await _context.SaveChangesAsync();
        }

        // ✅ Existing relationship logic (unchanged)
        await UpdateRelationshipTablesAsync(Activity.Id);

        // ✅ TASKS: MATCHES KEY STAKEHOLDER PATTERN

        // Step 1: Remove existing
        _context.ActivityTasks.RemoveRange(
            _context.ActivityTasks.Where(t => t.ActivityId == Activity.Id)
        );

        // Step 2: Reinsert current UI state
        if (TaskTexts != null && TaskTexts.Any())
        {
            foreach (var taskText in TaskTexts)
            {
                if (!string.IsNullOrWhiteSpace(taskText))
                {
                    _context.ActivityTasks.Add(new ActivityTask
                    {
                        Task = taskText.Trim(),
                        ActivityId = Activity.Id
                    });
                }
            }
        }

        // Step 3: Save once
        await _context.SaveChangesAsync();

        return RedirectToPage("./Index");
    }

    private async Task UpdateRelationshipTablesAsync(int activityId)
    {
        _context.AssignedTo.RemoveRange(
            _context.AssignedTo.Where(x => x.ActivityId == activityId));

        _context.KeyStakeholders.RemoveRange(
            _context.KeyStakeholders.Where(x => x.ActivityId == activityId));

        foreach (var employeeId in SelectedAssignedEmployeeIds)
        {
            _context.AssignedTo.Add(new AssignedTo
            {
                ActivityId = activityId,
                EmployeeId = employeeId
            });
        }

        foreach (var employeeId in SelectedStakeholderIds)
        {
            _context.KeyStakeholders.Add(new KeyStakeholder
            {
                ActivityId = activityId,
                EmployeeId = employeeId
            });
        }

        await _context.SaveChangesAsync();
    }

    public async Task<JsonResult> OnGetSearchEmployeesAsync(string term)
    {
        if (string.IsNullOrWhiteSpace(term))
        {
            return new JsonResult(new List<object>());
        }

        var results = await _context.Employees
            .Where(e => e.Name != null &&
                        EF.Functions.Like(e.Name, $"%{term}%"))
            .OrderBy(e => e.Name)
            .Take(10)
            .Select(e => new
            {
                id = e.EmployeeId,
                name = e.Name
            })
            .ToListAsync();

        return new JsonResult(results);
    }

    private async Task LoadLookups()
    {
        CategoryOptions = new SelectList(
            await _context.Categories.Where(x => x.Active == 1).OrderBy(x => x.Description).ToListAsync(),
            "CategoryNumber",
            "Description"
        );

        ProgressOptions = new SelectList(
            await _context.Progresses.Where(x => x.Active == 1).OrderBy(x => x.Description).ToListAsync(),
            "ProgressNumber",
            "Description"
        );

        PriorityOptions = new SelectList(
            await _context.Priorities.Where(x => x.Active == 1).OrderBy(x => x.Description).ToListAsync(),
            "PriorityNumber",
            "Description"
        );

        ItemTypeOptions = new SelectList(
            await _context.ItemTypes.Where(x => x.Active == 1).OrderBy(x => x.Description).ToListAsync(),
            "ItemTypeNumber",
            "Description"
        );

        ImoAreaOptions = new SelectList(
            await _context.ImoAreas.Where(x => x.Active == 1).OrderBy(x => x.Description).ToListAsync(),
            "ImoAreaNumber",
            "Description"
        );

        EmployeeOptions = new SelectList(
            await _context.Employees.OrderBy(x => x.Name).ToListAsync(),
            "EmployeeId",
            "Name"
        );
    }
}