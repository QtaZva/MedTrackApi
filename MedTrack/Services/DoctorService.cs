using MedTrack.Models;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace MedTrack.Services
{
    public class DoctorService
    {
        private readonly IMongoCollection<Doctor> _doctorsCollection;

        public DoctorService(IOptions<MongoDBSettings> mongoSettings, IMongoClient mongoClient)
        {
            var database = mongoClient.GetDatabase(mongoSettings.Value.DatabaseName);
            _doctorsCollection = database.GetCollection<Doctor>("doctors");
        }
        public async Task<Doctor?> GetByIdAsync(string id) =>
            await _doctorsCollection.Find(x => x.Id == id).FirstOrDefaultAsync();

        public async Task<List<Doctor>> GetAsync() =>
            await _doctorsCollection.Find(_ => true).ToListAsync();

        public async Task<Doctor?> GetAsync(string id) =>
            await _doctorsCollection.Find(x => x.Id == id).FirstOrDefaultAsync();

        public async Task CreateAsync(Doctor doctor) =>
            await _doctorsCollection.InsertOneAsync(doctor);

        public async Task UpdateAsync(string id, Doctor doctor) =>
            await _doctorsCollection.ReplaceOneAsync(x => x.Id == id, doctor);

        public async Task RemoveAsync(string id) =>
            await _doctorsCollection.DeleteOneAsync(x => x.Id == id);
    }
}
