using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using invitation_api.DTOs;
using invitation_api.Models;
using invitation_api.Models.enums;
using invitation_api.Services;
using Microsoft.AspNetCore.Mvc;

namespace invitation_api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class InviteController(InviteService service) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult> Get() => Ok(await service.GetAll());

        [HttpGet("{id}")]
        public async Task<ActionResult> Get(string id)
        {
            var invite = await service.GetById(id);
            return invite is null ? NotFound() : Ok(invite);
        }

        [HttpPost]
        public async Task<ActionResult> Post(DefaultInviteDto dto)
        {
            var invite = new Invite
            {
                SenderId = dto.SenderId,
                ReceiverEmail = dto.ReceiverEmail,
                ContextId = dto.ContextId,
                ContextType = dto.ContextType,
                ExpiresAt = dto.ExpiresAt,
                Status = InviteStatus.Pending,
                CreatedAt = DateTime.UtcNow
            };

            await service.Create(invite);

            return CreatedAtAction(nameof(Get), new { id = invite.Id }, invite);
    
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> Put(string id, Invite invite)
        {
            invite.Id = id;
            await service.Update(id, invite);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(string id)
        {
            await service.Delete(id);
            return NoContent();
        }
    }
}