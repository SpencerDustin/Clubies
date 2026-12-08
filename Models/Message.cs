using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System.ComponentModel.DataAnnotations;

namespace Clubies.Models
{
    public class Message
    {
        [BsonId]
        public ObjectId Id { get; set; }
        public ObjectId SenderId { get; set; }
        [StringLength(500,MinimumLength = 1, ErrorMessage = "Message cannot be empty.")]
        public string Content { get; set; }
        public string SenderName { get; set; } = "";
        public DateTime TimeStamp { get; set; }
    }
}
