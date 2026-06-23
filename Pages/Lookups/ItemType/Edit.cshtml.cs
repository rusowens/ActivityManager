using ActivityManager.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ActivityManager.Pages.Lookups.ItemType;

public class EditModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public EditModel(ApplicationDbContext context)
    {
        _context = context;
    }

    [BindProperty]
    public ActivityManager.Models.ItemType Item { get; set; } = new();

    [BindProperty]
    public bool IsActive { get; set; }

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id.HasValue)
        {
            Item = await _context.ItemTypes.FindAsync(id.Value)
                ?? new ActivityManager.Models.ItemType();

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

        Item.Active = IsActive ? 1 : 0;

        if (Item.ItemTypeNumber == 0)
        {
            _context.ItemTypes.Add(Item);
        }
        else
        {
            _context.ItemTypes.Update(Item);
        }

        await _context.SaveChangesAsync();

        return RedirectToPage("./Index");
    }
}