using System.Diagnostics;
using MemorandumSistema.Models;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
using System.Threading.Tasks;

namespace MemorandumSistema.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        /// <summary>
        /// Vista para probar el consumo de la API interna.
        /// Demuestra el consumo de API como requisito del proyecto.
        /// </summary>
        /// <returns>Vista con resultados de la API</returns>
        public async Task<IActionResult> TestApi()
        {
            try
            {
                // Crear cliente HTTP
                using var client = new HttpClient();

                // Construir URL de nuestra propia API
                var apiUrl = $"{Request.Scheme}://{Request.Host}/api/MemorandumApi";

                // Consumir nuestra propia API (GET todos los memorandums)
                var response = await client.GetAsync(apiUrl);

                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    ViewData["ApiResult"] = content;
                    ViewData["ApiStatus"] = "✅ API funcionando correctamente";
                    ViewData["StatusCode"] = $"Código: {(int)response.StatusCode} ({response.StatusCode})";
                }
                else
                {
                    ViewData["ApiResult"] = $"Error: {response.StatusCode}";
                    ViewData["ApiStatus"] = "⚠️ API respondió con error";
                    ViewData["StatusCode"] = $"Código: {(int)response.StatusCode} ({response.StatusCode})";
                }
            }
            catch (Exception ex)
            {
                ViewData["ApiResult"] = $"Error: {ex.Message}";
                ViewData["ApiStatus"] = "❌ Error al consumir API";
                ViewData["StatusCode"] = "Código: Error de conexión";
            }

            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}