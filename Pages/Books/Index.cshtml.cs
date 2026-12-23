using Book_Management_System.Data;
using Book_Management_System.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Book_Management_System.Pages.Books
{
    public class IndexModel : PageModel
    {
        private readonly BookRepository _repository;

        public IndexModel(BookRepository repository)
        {
            _repository = repository;
        }

        public List<Book> Books { get; set; } = new();

        public async Task OnGetAsync()
        {
            Books = await _repository.GetAllAsync();
        }
    }
}
