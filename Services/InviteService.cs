using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using invitation_api.Models;
using invitation_api.Repositories;

namespace invitation_api.Services
{
    public class InviteService(InviteRepository repository, RabbitMQService rabbitMQService)
    {
        public Task<List<Invite>> GetAll() => repository.GetAllAsync();
        public Task<Invite?> GetById(string id) => repository.GetByIdAsync(id);
        public Task Create(Invite invite)  {

            rabbitMQService.SendMessage<Invite>(invite);
            
            return repository.CreateAsync(invite);

        }
        public Task Update(string id, Invite invite) => repository.UpdateAsync(id, invite);
        public Task Delete(string id) => repository.DeleteAsync(id);
    }
}