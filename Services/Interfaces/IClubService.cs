using Clubies.Models;
using Microsoft.EntityFrameworkCore.Internal;
using MongoDB.Bson;

namespace Clubies.Services.Interfaces
{
    public interface IClubService
    {
        // CREATE
        public Task CreateClub(Club club);

        // READ ALL
        public Task<List<Club>> GetAllClubs();

        // READ BY ID
        public Task<Club?> GetByClubId(ObjectId id);

        //READ BY NAME

        public Task<Club?> GetByName(string name);

        // UPDATE
        public Task UpdateClub(Club club);
        // DELETE
        public Task DeleteClub(Club club);

        // READ BY NAME
        public Task<Club?> GetByClubName(string name);

        public Task<List<Club>> GetClubsForUserAsync(ObjectId userId);

    }
}
