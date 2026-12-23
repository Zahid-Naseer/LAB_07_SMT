using Book_Management_System.Data;
using Book_Management_System.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Book_Management_System.Pages.Books
{
    public class CreateModel : PageModel
    {
        private readonly BookRepository _repository;

        public CreateModel(BookRepository repository)
        {
            _repository = repository;
        }

        [BindProperty]
        public Book Book { get; set; } = new();

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            await _repository.CreateAsync(Book);
            return RedirectToPage("Index");
        }
    }
}
