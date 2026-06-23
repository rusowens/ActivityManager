using ActivityManager.Data;
using ActivityManager.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ActivityManager.Pages.Lookups.Employee;

public class EditModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public EditModel(ApplicationDbContext context)
    {
        _context = context;
    }

    [BindProperty]
    public ActivityManager.Models.Employee Item { get; set; } = new();

    public SelectList EmployeeOptions { get; set; } = new SelectList(new List<SelectListItem>());

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        EmployeeOptions = new SelectList(
            await _context.Employees.OrderBy(x => x.Name).ToListAsync(),
            "EmployeeId",
            "Name");

        if (id.HasValue)
        {
            Item = await _context.Employees.FindAsync(id.Value) ?? new ActivityManager.Models.Employee();
        }

        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            EmployeeOptions = new SelectList(
                await _context.Employees.OrderBy(x => x.Name).ToListAsync(),
                "EmployeeId",
                "Name");
            return Page();
        }

        if (Item.EmployeeId == 0)
        {
            _context.Employees.Add(Item);
        }
        else
        {
            _context.Employees.Update(Item);
        }

        await _context.SaveChangesAsync();
        return RedirectToPage("./Index");
    }
}
