using ActivityManager.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ActivityManager.Pages.Lookups.Progress;

public class EditModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public EditModel(ApplicationDbContext context)
    {
        _context = context;
    }

    [BindProperty]
    public ActivityManager.Models.Progress Item { get; set; } = new();

    // ✅ ADD THIS (for checkbox binding)
    [BindProperty]
    public bool IsActive { get; set; }

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id.HasValue)
        {
            Item = await _context.Progresses.FindAsync(id.Value)
                ?? new ActivityManager.Models.Progress();

            // ✅ Set checkbox from DB value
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

        // ✅ Convert checkbox → int
        Item.Active = IsActive ? 1 : 0;

        if (Item.ProgressNumber == 0)
        {
            _context.Progresses.Add(Item);
        }
        else
        {
            _context.Progresses.Update(Item);
        }

        await _context.SaveChangesAsync();

        return RedirectToPage("./Index");
    }
}
