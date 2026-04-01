using Consultorio.Mvc.Models;
using Microsoft.AspNetCore.Mvc;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Consultorio.Mvc.Controllers
{
    public class ConsultoriosController  : Controller
    {
        private HttpClient _apiClient;
        private readonly JsonSerializerOptions _jsonOptions;

        public ConsultoriosController(IHttpClientFactory httpClientFactory)
        {
            _apiClient = httpClientFactory.CreateClient("Consultorio.Api");
            _jsonOptions = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        }

        public async Task<IActionResult> Index()
        {
            var resp = await _apiClient.GetAsync("api/Consultorios");
            if (resp.IsSuccessStatusCode)
            {
                var json = await resp.Content.ReadAsStringAsync();
                var consultorios = JsonSerializer.Deserialize<List<ConsultorioView>>(json, _jsonOptions);

                return View(consultorios);
            }
            return View(new List<ConsultorioView>());
        }

        public async Task<IActionResult> CriarConsultorio()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CriarConsultorio(ConsultorioView p)
        {
            p.Uf = "a";
            p.Localidade = "a";
            p.Logradouro = "a";
            p.Bairro = "a";

            ModelState.Remove("Uf");
            ModelState.Remove("Localidade");
            ModelState.Remove("Logradouro");
            ModelState.Remove("Bairro");
                if (!ModelState.IsValid) return View(p);
            var content = new StringContent(JsonSerializer.Serialize(p), System.Text.Encoding.UTF8, "application/json");
            var resp = await _apiClient.PostAsync("api/Consultorios", content);
            if (resp.IsSuccessStatusCode) return RedirectToAction("Index");
            ModelState.AddModelError("", "Erro ao cadastrar o paciente");
            return View(p);
        }

        public async Task<IActionResult> DeletarConsultorio(int id)
        {
            var resposta = await _apiClient.GetAsync($"api/Consultorio/{id}");
            if (resposta.IsSuccessStatusCode)
            {
                var json = await resposta.Content.ReadAsStringAsync();
                var consultorio = JsonSerializer.Deserialize<ConsultorioView>(json, _jsonOptions);
                return View(consultorio);
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> Deletar(int id)
        {
            var resposta = await _apiClient.DeleteAsync($"api/Consultorio/{id}");
            if (resposta.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }

            return RedirectToAction(nameof(DeletarConsultorio), new { id });

        }

        public async Task<ActionResult> EditarConsultorio(int id)
        {
            var resposta = await _apiClient.GetAsync($"api/Consultorio/{id}");
            if (resposta.IsSuccessStatusCode)
            {
                var json = await resposta.Content.ReadAsStringAsync();
                var consultorio = JsonSerializer.Deserialize<ConsultorioView>(json, _jsonOptions);
                return View(consultorio);
            }
            return NotFound();
        }
        [HttpPost]
        public async Task<IActionResult> EditarConsultorio(ConsultorioView p, int id)
        {
            if (id != p.Id) return BadRequest();
            if (!ModelState.IsValid) return View(p);

            var content = new StringContent(JsonSerializer.Serialize(p), System.Text.Encoding.UTF8, "application/json");

            var resp = await _apiClient.PutAsync($"api/Consultorio/{id}", content);

            if (resp.IsSuccessStatusCode) return RedirectToAction("Index");

            ModelState.AddModelError("", "Erro no cadastro");

            return View(p);

        }
    }
}
