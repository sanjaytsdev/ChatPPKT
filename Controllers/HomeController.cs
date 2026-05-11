using ChatPPKT.Models;
using ChatPPKT.Services;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace ChatPPKT.Controllers
{
    public class HomeController : Controller
    {

        private readonly OllamaService _ollama;

        public HomeController(OllamaService ollama)
        {
            _ollama = ollama;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Ask(ChatRequest request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.Message))
            {
                return Json(new ChatResponse
                {
                    Reply = "Please enter a message."
                });
            }

            var response = await _ollama.AskAsync(request);

            return Json(response);
        }
    }
}
