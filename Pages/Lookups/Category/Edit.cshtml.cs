using ActivityManager.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ActivityManager.Pages.Lookups.Category;

public class EditModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public EditModel(ApplicationDbContext context)
    {
        _context = context;
    }

    [BindProperty]
    public ActivityManager.Models.Category Item { get; set; } = new();

    [BindProperty]
    public bool IsActive { get; set; }

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id.HasValue)
        {
            Item = await _context.Categories.FindAsync(id.Value)
                   ?? new ActivityManager.Models.Category();

            // Set checkbox based on DB value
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

        // Convert checkbox -> int
        Item.Active = IsActive ? 1 : 0;

        if (Item.CategoryNumber == 0)
        {
            _context.Categories.Add(Item);
        }
        else
        {
            _context.Categories.Update(Item);
        }

        await _context.SaveChangesAsync();

        return RedirectToPage("./Index");
    }
}
