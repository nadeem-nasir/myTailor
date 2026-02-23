using MyTailor.Core;
using MyTailor.Core.Entities;
using MyTailor.Core.RepositoryInterfaces;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace MyTailor.Web.Pages.ToDoRazorPage
{
    public class PopulateModel : PageModel
    {
        private readonly IRepository<ToDoItem> _todoRepository;

        public PopulateModel(IRepository<ToDoItem> todoRepository)
        {
            _todoRepository = todoRepository;
        }

        public int RecordsAdded { get; set; }

        public void OnGet()
        {
            RecordsAdded = DatabasePopulator.PopulateDatabase(_todoRepository);
        }
    }
}
