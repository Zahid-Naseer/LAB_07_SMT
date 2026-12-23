using Book_Management_System.Data;
using Book_Management_System.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Book_Management_System.Pages.Books
{
    public class DeleteModel : PageModel
    {
        private readonly BookRepository _repository;

        public DeleteModel(BookRepository repository)
        {
            _repository = repository;
        }

        [BindProperty]
        public Book Book { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var book = await _repository.GetByIdAsync(id);
            if (book == null)
            {
                return NotFound();
            }

            Book = book;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            await _repository.DeleteAsync(Book.Id);
            return RedirectToPage("Index");
        }
    }
}
