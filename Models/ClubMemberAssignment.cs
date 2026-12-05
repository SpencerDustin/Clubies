using MongoDB.Bson;

namespace Clubies.Models
{
    public class ClubMemberAssignment
    {
        required public User User { get; set; }
        public string Role { get; set; } = "Member";
        public bool Remove { get; set; } = false;
    }
}
