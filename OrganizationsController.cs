using Microsoft.AspNetCore.Mvc;
using LAMA_API.Models;
using LAMA_API.Service;

namespace LAMA_API.Controllers
{
    [ApiController]
    [Route("api/organizations")]
    public class OrganizationsController : ControllerBase
    {
        private readonly OrganizationService _organizationService;

        public OrganizationsController(OrganizationService organizationService)
        {
            _organizationService = organizationService;
        }

        [HttpPost]
        public async Task<ActionResult<Organization>> CreateOrganization([FromBody] Organization organization)
        {
            try
            {
                var userId = HttpContext.Items["UserId"]?.ToString();
                if (string.IsNullOrEmpty(userId))
                    return Unauthorized(new { mensaje = "Usuario no autenticado" });

                var newOrg = await _organizationService.CreateAsync(organization, userId);
                return CreatedAtAction(nameof(GetOrganization), new { id = newOrg.Id }, newOrg);
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }

        [HttpGet]
        public async Task<ActionResult<List<Organization>>> GetUserOrganizations()
        {
            try
            {
                var userId = HttpContext.Items["UserId"]?.ToString();
                if (string.IsNullOrEmpty(userId))
                    return Unauthorized(new { mensaje = "Usuario no autenticado" });

                var organizations = await _organizationService.GetUserOrganizationsAsync(userId);
                return Ok(organizations);
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Organization>> GetOrganization(string id)
        {
            try
            {
                var organization = await _organizationService.GetByIdAsync(id);
                
                if (organization == null)
                    return NotFound(new { mensaje = "Organización no encontrada" });

                return Ok(organization);
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> UpdateOrganization(string id, [FromBody] Organization organization)
        {
            try
            {
                organization.Id = id;
                await _organizationService.UpdateAsync(id, organization);
                return Ok(new { mensaje = "Organización actualizada exitosamente" });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Forbid(ex.Message);
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteOrganization(string id)
        {
            try
            {
                await _organizationService.DeleteAsync(id);
                return Ok(new { mensaje = "Organización eliminada exitosamente" });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Forbid(ex.Message);
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }

        [HttpGet("{id}/members")]
        public async Task<ActionResult<List<OrganizationMember>>> GetOrganizationMembers(string id)
        {
            try
            {
                var members = await _organizationService.GetOrganizationMembersAsync(id);
                return Ok(members);
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }

        [HttpPost("{id}/members")]
        public async Task<ActionResult<OrganizationMember>> AddMember(string id, [FromBody] AddMemberRequest request)
        {
            try
            {
                var member = await _organizationService.AddMemberAsync(
                    id, 
                    request.UserId, 
                    request.Role, 
                    request.Email
                );
                return CreatedAtAction(nameof(GetOrganizationMembers), new { id = id }, member);
            }
            catch (UnauthorizedAccessException ex)
            {
                return Forbid(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { mensaje = ex.Message });
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }

        [HttpDelete("{id}/members/{userId}")]
        public async Task<ActionResult> RemoveMember(string id, string userId)
        {
            try
            {
                await _organizationService.RemoveMemberAsync(id, userId);
                return Ok(new { mensaje = "Miembro eliminado exitosamente" });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Forbid(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }

        [HttpPut("{id}/members/{userId}/role")]
        public async Task<ActionResult> UpdateMemberRole(string id, string userId, [FromBody] UpdateRoleRequest request)
        {
            try
            {
                await _organizationService.UpdateMemberRoleAsync(id, userId, request.Role);
                return Ok(new { mensaje = "Rol actualizado exitosamente" });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Forbid(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }

        [HttpGet("{id}/can-add-member")]
        public async Task<ActionResult<bool>> CanAddMember(string id)
        {
            try
            {
                var canAdd = await _organizationService.CanAddMember(id);
                return Ok(new { canAdd, memberCount = await _organizationService.GetMemberCountAsync(id) });
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }
    }

    public class AddMemberRequest
    {
        public string UserId { get; set; } = "";
        public string Role { get; set; } = "member";
        public string Email { get; set; } = "";
    }

    public class UpdateRoleRequest
    {
        public string Role { get; set; } = "";
    }
}
