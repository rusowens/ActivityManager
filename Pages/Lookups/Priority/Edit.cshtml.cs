using ActivityManager.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ActivityManager.Pages.Lookups.Priority;

public class EditModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public EditModel(ApplicationDbContext context)
    {
        _context = context;
    }

    [BindProperty]
    public ActivityManager.Models.Priority Item { get; set; } = new();

    // ✅ ADD THIS
    [BindProperty]
    public bool IsActive { get; set; }

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id.HasValue)
        {
            Item = await _context.Priorities.FindAsync(id.Value)
                ?? new ActivityManager.Models.Priority();

            // ✅ SET checkbox value
            IsActive = Item.Active == 1;
        }

        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        // ✅ CONVERT checkbox → int
        Item.Active = IsActive ? 1 : 0;

        if (Item.PriorityNumber == 0)
        {
            _context.Priorities.Add(Item);
        }
        else
        {
            _context.Priorities.Update(Item);
        }

        await _context.SaveChangesAsync();

        return RedirectToPage("./Index");
    }
}
