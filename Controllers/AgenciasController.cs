using System.Net.Http;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;

namespace DriveNow.MVC.Controllers
{
    public class AgenciasController : Controller
    {
        private readonly HttpClient _apiClient;
        private readonly JsonSerializerOptions _jsonOptions;

        public AgenciasController(HttpClient apiClient)
        {
            _apiClient = apiClient;
            _jsonOptions = new JsonSerializerOptions();
        }
        public async Task<IActionResult> Index()
        {
            var resp = await _apiClient.GetAsync("/api/clientes");
            if (resp.IsSuccessStatusCode)
            {
                var json = await resp.Content.ReadAsStringAsync();
                var clientes = JsonSerializer.Deserialize<List<Models.Cliente>>(json, _jsonOptions);
                return View(clientes);
            }
            return View(new List<Models.Cliente>());
        }
        public async Task<IActionResult> CriarAgencia(Models.Cliente c)
        {
            if
                (!ModelState.IsValid) return View(c);
            var content = new StringContent(JsonSerializer.Serialize(c, _jsonOptions), System.Text.Encoding.UTF8, "application/json");
            var resp = await _apiClient.PostAsync("/api/clientes", content);
            if (resp.IsSuccessStatusCode) return RedirectToAction("Index");
            ModelState.AddModelError(string.Empty, "Erro ao criar cliente");
            return View(c);
        }

        [HttpPost]
        public async Task<IActionResult> DeletarAgencia(int id)
        {
            var resp = await _apiClient.DeleteAsync($"/api/clientes/{id}");
            if (resp.IsSuccessStatusCode) return RedirectToAction("Index");
            ModelState.AddModelError(string.Empty, "Erro ao deletar cliente");
            return RedirectToAction("Index");
        }
        [HttpPost]
        public async Task<IActionResult> EditarAgencia(Models.Cliente c)
        {
            if (!ModelState.IsValid) return View(c);
            var content = new StringContent(JsonSerializer.Serialize(c, _jsonOptions), System.Text.Encoding.UTF8, "application/json");
            var resp = await _apiClient.PutAsync($"/api/clientes/{c.Id}", content);
            if (resp.IsSuccessStatusCode) return RedirectToAction("Index");
            ModelState.AddModelError(string.Empty, "Erro ao editar cliente");
            return View(c);
        }
    }
}

