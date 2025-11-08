using LAMA_API.Models;
using LAMA_API.Services;
using Microsoft.AspNetCore.Mvc;

namespace LAMA_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MagicLinkController : ControllerBase
    {
        private readonly MagicLinkService _magicLinkService;

        public MagicLinkController(MagicLinkService magicLinkService)
        {
            _magicLinkService = magicLinkService;
        }

        [HttpPost("generate")]
        public async Task<IActionResult> GenerateMagicLink([FromBody] GenerateLinkRequest request)
        {
            var userId = HttpContext.Items["UserId"]?.ToString();
            if (string.IsNullOrEmpty(userId))
                return Unauthorized(new { mensaje = "Usuario no autenticado" });

            if (string.IsNullOrWhiteSpace(request.Cedula))
                return BadRequest(new { mensaje = "La cédula es requerida" });

            var magicLink = await _magicLinkService.CreateMagicLinkAsync(request.Cedula, userId, request.HoursValid);

            if (magicLink == null)
                return NotFound(new { mensaje = "No se encontró un miembro con esa cédula en tus registros" });

            var baseUrl = $"{Request.Scheme}://{Request.Host}";
            var fullLink = $"{baseUrl}/magic/{magicLink.Token}";

            return Ok(new
            {
                token = magicLink.Token,
                link = fullLink,
                expiresAt = magicLink.ExpiresAt,
                cedula = magicLink.Cedula,
                mensaje = "Link mágico generado exitosamente. Comparte este link con el usuario."
            });
        }

        [HttpGet("data/{token}")]
        public async Task<IActionResult> GetMiembroData(string token)
        {
            var miembro = await _magicLinkService.GetMiembroByTokenAsync(token);

            if (miembro == null)
                return NotFound(new { mensaje = "Link inválido o expirado" });

            return Ok(miembro);
        }

        [HttpPut("update/{token}")]
        public async Task<IActionResult> UpdateMiembro(string token, [FromBody] Miembro miembro)
        {
            var success = await _magicLinkService.UpdateMiembroByTokenAsync(token, miembro);

            if (!success)
                return NotFound(new { mensaje = "Link inválido o expirado" });

            return Ok(new { mensaje = "Datos actualizados correctamente" });
        }

        [HttpDelete("delete/{token}")]
        public async Task<IActionResult> DeleteMiembro(string token)
        {
            var success = await _magicLinkService.DeleteMiembroByTokenAsync(token);

            if (!success)
                return NotFound(new { mensaje = "Link inválido o expirado" });

            return Ok(new { mensaje = "Miembro eliminado correctamente" });
        }
    }

    public class GenerateLinkRequest
    {
        public string Cedula { get; set; } = "";
        public int HoursValid { get; set; } = 24;
    }
}
