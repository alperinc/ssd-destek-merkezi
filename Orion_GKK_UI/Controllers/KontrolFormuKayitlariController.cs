using Microsoft.AspNetCore.Mvc;
using Orion_GKK_UI.Dtos.KontrolFormuKayitDtos;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using Newtonsoft.Json;
using System.Text;

namespace Orion_GKK_UI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Microsoft.AspNetCore.Authorization.Authorize(Roles = "Admin")]
    public class KontrolFormuKayitlariController : ControllerBase
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public KontrolFormuKayitlariController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetKontrolFormuKayitlar(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync($"/api/KontrolFormuKayitlari/KontrolFormu/{id}");
            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<List<KontrolFormuKayitDto>>(jsonData);
                return Ok(values);
            }
            return NotFound();
        }

        [HttpPost]
        public async Task<IActionResult> UpdateKontrolFormuKayit(UpdateKontrolFormuKayitDto updateKontrolFormuKayitDto)
        {
            var client = _httpClientFactory.CreateClient();
            var jsonData = JsonConvert.SerializeObject(updateKontrolFormuKayitDto);
            var content = new StringContent(jsonData, Encoding.UTF8, "application/json");
            var response = await client.PutAsync("/api/KontrolFormuKayitlari", content);
            if (response.IsSuccessStatusCode)
            {
                return Ok("Kontrol Formu Kaydı Başarıyla Güncellendi");
            }
            var responseContent = await response.Content.ReadAsStringAsync();
            return BadRequest(responseContent);
        }
    }
}
