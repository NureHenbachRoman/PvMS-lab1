using Microsoft.AspNetCore.Mvc;

namespace ClientSide.Controllers
{
    public class HomeController : Controller
    {
        private readonly HttpClient _httpClient;
        public HomeController(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ChangeString(string input)
        {
            if (string.IsNullOrEmpty(input))
            {
                ViewBag.Result = "Помилка: введіть рядок!";
                return View("Index");
            }

            string apiUrl = $"http://192.168.0.104:5234/String?value={System.Net.WebUtility.UrlEncode(input)}";

            try
            {
                var response = await _httpClient.GetAsync(apiUrl);
                response.EnsureSuccessStatusCode();
                var result = await response.Content.ReadAsStringAsync();

                ViewBag.Result = result;
            }
            catch (Exception ex)
            {
                ViewBag.Result = $"Помилка з'єднання: {ex.Message}";
            }

            return View("Index");
        }
    }
}