using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Galmati_Marius_Lab2.Data;
using Galmati_Marius_Lab2.Models;

namespace Galmati_Marius_Lab2.Pages.Books
{
    public class CreateModel : PageModel
    {
        private readonly Galmati_Marius_Lab2.Data.Galmati_Marius_Lab2Context _context;

        public CreateModel(Galmati_Marius_Lab2.Data.Galmati_Marius_Lab2Context context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
            try
            {
                ViewData["PublisherID"] = new SelectList(_context.Set<Publisher>(), "ID", "PublisherName");
                var authors = _context.Authors.ToList();
                ViewData["AuthorsID"] = new SelectList(authors, "ID", "FullName");
            }
            catch (Exception ex)
            {
                // If Authors table doesn't exist yet, set empty SelectList
                ViewData["AuthorsID"] = new SelectList(new List<Models.Authors>(), "ID", "FullName");
            }
            return Page();
        }

        [BindProperty]
        public Book Book { get; set; } = default!;

        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Book.Add(Book);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
