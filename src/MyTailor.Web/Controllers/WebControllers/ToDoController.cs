using MyTailor.Core;
using MyTailor.Core.Entities;
using MyTailor.Core.RepositoryInterfaces;
using Microsoft.AspNetCore.Mvc;

namespace MyTailor.Web.Controllers.WebControllers
{
    public class ToDoController : BaseWebController
    {
        private readonly IRepository<ToDoItem> _todoRepository;

        public ToDoController(IRepository<ToDoItem> todoRepository)
        {
            _todoRepository = todoRepository;
        }

        public IActionResult Index()
        {
            var items = _todoRepository.List();
            return View(items);
        }

        public IActionResult Populate()
        {
            int recordsAdded = DatabasePopulator.PopulateDatabase(_todoRepository);
            return Ok(recordsAdded);
        }
    }
}
