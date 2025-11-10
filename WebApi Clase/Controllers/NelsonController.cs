using Microsoft.AspNetCore.Mvc;

namespace WebApi_Clase.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NelsonController : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> NelsonPosta()
        {
            string url = "http://localhost:7167/api/JuanPosta";

            HttpClient client = new HttpClient();

            HttpResponseMessage response = await client.GetAsync(url);

            if (!response.IsSuccessStatusCode)
            {
                return StatusCode((int)response.StatusCode, "Error al pasar a la siguente posta");

            }

            string contenido = await response.Content.ReadAsStringAsync();
            Console.WriteLine("Nelson pasa la posta");
            return Ok(contenido);


        }
    }
}
