using ActivityManager.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ActivityManager.Pages.Lookups.ImoArea;

public class EditModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public EditModel(ApplicationDbContext context)
    {
        _context = context;
    }

    [BindProperty]
    public ActivityManager.Models.ImoArea Item { get; set; } = new();

    // ✅ ADD THIS (bind checkbox to bool)
    [BindProperty]
    public bool IsActive { get; set; }

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id.HasValue)
        {
            Item = await _context.ImoAreas.FindAsync(id.Value)
                ?? new ActivityManager.Models.ImoArea();

            // ✅ SET checkbox from DB value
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

        if (Item.ImoAreaNumber == 0)
        {
            _context.ImoAreas.Add(Item);
        }
        else
        {
            _context.ImoAreas.Update(Item);
        }

        await _context.SaveChangesAsync();

        return RedirectToPage("./Index");
    }
}
