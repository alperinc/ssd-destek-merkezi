using Microsoft.AspNetCore.Mvc;
using Orion_GKK_UI.Dtos.KontrolKayitDtos;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Net.Http;
using Newtonsoft.Json;
using System.Text;

namespace Orion_GKK_UI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Microsoft.AspNetCore.Authorization.Authorize(Roles = "Admin")]
    public class KontrolKayitController : ControllerBase
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public KontrolKayitController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetKontrolKayitlar(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync($"/api/KontrolKayitlari/{id}");
            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<List<KontrolKayitDto>>(jsonData);
                return Ok(values);
            }
            return NotFound();
        }

        [HttpPost]
        public async Task<IActionResult> UpdateKontrolKayit(UpdateKontrolKayitDto updateKontrolKayitDto)
        {
            var client = _httpClientFactory.CreateClient();
            var jsonData = JsonConvert.SerializeObject(updateKontrolKayitDto);
            var content = new StringContent(jsonData, Encoding.UTF8, "application/json"); // Content-Type eklendi
            var response = await client.PutAsync("/api/KontrolKayitlari", content);
            if (response.IsSuccessStatusCode)
            {
                return Ok("Kontrol Kaydı Başarıyla Güncellendi");
            }
            var responseContent = await response.Content.ReadAsStringAsync();
            return BadRequest(responseContent);
        }


    }
}
