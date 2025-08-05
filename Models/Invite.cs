using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using invitation_api.Models.enums;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
namespace invitation_api.Models
{
    public class Invite
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }

        public string SenderId { get; set; }
        public string? ReceiverId { get; set; }
        public string ReceiverEmail { get; set; }
        public string ContextId { get; set; }
        public string ContextType { get; set; }
        public InviteStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime ExpiresAt { get; set; }

        public string? Token { get; set; }
    }
}