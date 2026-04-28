using System.Net.Http;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;

namespace DriveNow.MVC.Controllers
{
    public class VeiculosController : Controller
    {
        private readonly HttpClient _apiClient;
        private readonly JsonSerializerOptions _jsonOptions;
        private readonly IWebHostEnvironment _webHost;

        public VeiculosController(HttpClient apiClient, IWebHostEnvironment web)
        {
            _apiClient = apiClient;
            _jsonOptions = new JsonSerializerOptions();
            _webHost = web;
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
        public async Task<IActionResult> CriarVeiculo(Models.Cliente c)
        {
            if
                (!ModelState.IsValid) return View(c);
            var content = new StringContent(JsonSerializer.Serialize(c, _jsonOptions), System.Text.Encoding.UTF8, "application/json");
            var resp = await _apiClient.PostAsync("/api/clientes", content);
            if (c.FotoUpload != null)
            {
                string pastaImagens = Path.Combine(_webHost.WebRootPath, "imagens", "veiculos");

                if (!Directory.Exists(pastaImagens))
                    Directory.CreateDirectory(pastaImagens);

                string nomeArquivo = Guid.NewGuid().ToString() + "_" + c.FotoUpload.FileName;
                string caminhoCompleto = Path.Combine(pastaImagens, nomeArquivo);

                using (var fileStream = new FileStream(caminhoCompleto, FileMode.Create))
                {
                    await c.FotoUpload.CopyToAsync(fileStream);
                }

                c.FotoUrl = "/imagens/veiculos/" + nomeArquivo;

            }


            if (resp.IsSuccessStatusCode) return RedirectToAction("Index");
            ModelState.AddModelError(string.Empty, "Erro ao criar cliente");
            return View(c);
        }

        [HttpPost]
        public async Task<IActionResult> DeletarVeiculo(int id)
        {
            var resp = await _apiClient.DeleteAsync($"/api/clientes/{id}");
            if (resp.IsSuccessStatusCode) return RedirectToAction("Index");
            ModelState.AddModelError(string.Empty, "Erro ao deletar cliente");
            return RedirectToAction("Index");
        }
        [HttpPost]
        public async Task<IActionResult> EditarVeiculo(Models.Cliente c)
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

