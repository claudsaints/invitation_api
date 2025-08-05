using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace invitation_api.DTOs
{
    public class DefaultInviteDto
    {
        public string SenderId { get; set; }
        public string ReceiverEmail { get; set; }
        public string ContextId { get; set; }
        public string ContextType { get; set; }
        public DateTime ExpiresAt { get; set; }
    }
}