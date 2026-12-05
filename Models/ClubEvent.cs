using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System.ComponentModel.DataAnnotations;

namespace Clubies.Models
{
    public class ClubEvent : IValidatableObject
    {
        [BsonId]
        public ObjectId Id { get; set; }
        public ObjectId PostedBy { get; set; }
        public string Description { get; set; } = "Event Information.";
        public DateTime TimeOfPost { get; set; }
        public DateTime DayOfEvent { get; set; } = DateTime.Now;

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (DayOfEvent <= DateTime.Now)
            {
                yield return new ValidationResult(
                    "Event must be scheduled in the future.",
                    // What properties will display this error information
                    new string[] {nameof(DayOfEvent)});
            }
        }


    }
}
