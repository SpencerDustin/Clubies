using Clubies.Models.Enums;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.Serialization;



namespace Clubies.Models
{
    public class Club
    {
        [BsonId]
        public ObjectId Id { get; set; } 
        [Required]
        public string Name { get; set; } = "";
        [Required]
        public string Description { get; set; } = "";
        public ObjectId Owner { get; set; }
        public List<ObjectId> ClubEvents { get; set; } = [];
        public List<ObjectId> Managers { get; set; } = [];
        public List<ObjectId> Channels { get; set; } = [];
        public List<ObjectId> Members { get; set; } = [];
        [NotMapped]
        public string? ClubPhoto { get; set; } = "Images/defaultclubimage.jpg";
        [Required]
        public List<Tags> ClubTags { get; set; } = [];
    }
}
