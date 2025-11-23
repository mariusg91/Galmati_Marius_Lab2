using Galmati_Marius_Lab2.Data;
using Galmati_Marius_Lab2.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Galmati_Marius_Lab2.Pages.Books
{
    [Authorize(Roles = "Admin")]
    public class CreateModel:BookCategoriesPageModel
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
            var book = new Book();
            book.BookCategories = new List<BookCategory>();
            PopulateAssignedCategoryData(_context, book);

            return Page();
        }

        [BindProperty]
        public Book Book { get; set; } = default!;


        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync(string[] selectedCategories)
        {
            var newBook = new Book();
            if (selectedCategories != null)
            {
                newBook.BookCategories = new List<BookCategory>();
                foreach (var cat in selectedCategories)
                {
                    var catToAdd = new BookCategory
                    {
                        CategoryID = int.Parse(cat)
                    };
                    newBook.BookCategories.Add(catToAdd);
                }
            }
            Book.BookCategories = newBook.BookCategories;
            _context.Book.Add(Book);
            await _context.SaveChangesAsync();
            return RedirectToPage("./Index");
        }
    }
}
