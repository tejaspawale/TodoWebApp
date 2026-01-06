using Microsoft.AspNetCore.Mvc;
using System.Text;
using System.Text.Json;
using Todo.Web.Models;
namespace Todo.Web.Controllers
{   
    public class TodoController : Controller
    {
        private readonly IHttpClientFactory _clientFactory;

        public TodoController(IHttpClientFactory clientFactory)
        {
            _clientFactory = clientFactory;
        }

        // READ ALL
        public async Task<IActionResult> Index()
        {
            var client = _clientFactory.CreateClient("TodoApi");

            var response = await client.GetAsync("todo/api/Todo");
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();

            var todos = JsonSerializer.Deserialize<List<TodoItem>>(
                json,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
            );

            return View(todos);
        }

        //Addd
        
                // SHOW CREATE FORM
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // HANDLE CREATE POST
        [HttpPost]
        public async Task<IActionResult> Create(TodoItem todo)
        {
            var client = _clientFactory.CreateClient("TodoApi");

            var json = JsonSerializer.Serialize(todo);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await client.PostAsync("todo/api/Todo", content);
            response.EnsureSuccessStatusCode();

            return RedirectToAction(nameof(Index));
        }



                // SHOW EDIT FORM
            [HttpGet]
            public async Task<IActionResult> Edit(int id)
            {
                var client = _clientFactory.CreateClient("TodoApi");

                var response = await client.GetAsync($"todo/api/Todo/{id}");
                response.EnsureSuccessStatusCode();

                var json = await response.Content.ReadAsStringAsync();
                var todo = JsonSerializer.Deserialize<TodoItem>(json,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                return View(todo);
            }

            // HANDLE EDIT POST
            [HttpPost]
            public async Task<IActionResult> Edit(int id, TodoItem todo)
            {
                var client = _clientFactory.CreateClient("TodoApi");

                var json = JsonSerializer.Serialize(todo);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await client.PutAsync($"todo/api/Todo/{id}", content);
                response.EnsureSuccessStatusCode();

                return RedirectToAction(nameof(Index));
            }


        // DELETE
        // DELETE
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var client = _clientFactory.CreateClient("TodoApi");

            var response = await client.DeleteAsync($"todo/api/Todo/{id}");
            response.EnsureSuccessStatusCode();

            return RedirectToAction(nameof(Index));
        }



    }
}