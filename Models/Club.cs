using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Clubies.Models.Enums;
using System.Text;
using System.ComponentModel.DataAnnotations;

namespace Clubies.Models
{
    public class Club
    {
        [BsonId]
        public ObjectId Id { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public string Description { get; set; } = "";
        public ObjectId Owner { get; set; }
        public List<ObjectId> ClubEvents { get; set; } = [];
        public List<ObjectId> Managers { get; set; } = [];
        public List<ObjectId> Channels { get; set; } = [];
        public List<ObjectId> Members { get; set; } = [];
        public string? ClubPhoto { get; set; } = "Images/defaultclubimage.jpg";
        public List<Tags>? ClubTags { get; set; } = [];


        public override string ToString()
        {
            StringBuilder sb = new StringBuilder($"Club: {Name}")
                .Append($" ({ClubTags})")
                .Append($"\n\tOwner ID: {Owner}")
                .Append($"Description: {Description}");

            return sb.ToString();
        }
    }
}
