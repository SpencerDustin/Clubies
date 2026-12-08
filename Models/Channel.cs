using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Clubies.Models
{
    public class Channel
    {
        [BsonId]
        public required ObjectId Id { get; set; }
        public required string Name { get; set; } = "General";
        public List<ObjectId> Messages { get; set; } = [];
    }
}
