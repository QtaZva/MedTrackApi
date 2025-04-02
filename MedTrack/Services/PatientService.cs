using MedTrack.Models;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace MedTrack.Services
{
    public class PatientService
    {
        private readonly IMongoCollection<Patient> _patientsCollection;

        public PatientService(IOptions<MongoDBSettings> mongoSettings, IMongoClient mongoClient)
        {
            var database = mongoClient.GetDatabase(mongoSettings.Value.DatabaseName);
            _patientsCollection = database.GetCollection<Patient>("patients");
        }

        public async Task<List<Patient>> GetAsync() =>
            await _patientsCollection.Find(_ => true).ToListAsync();

        public async Task<Patient?> GetAsync(string id) =>
            await _patientsCollection.Find(x => x.Id == id).FirstOrDefaultAsync();

        public async Task CreateAsync(Patient patient) =>
            await _patientsCollection.InsertOneAsync(patient);

        public async Task UpdateAsync(string id, Patient patient) =>
            await _patientsCollection.ReplaceOneAsync(x => x.Id == id, patient);

        public async Task RemoveAsync(string id) =>
            await _patientsCollection.DeleteOneAsync(x => x.Id == id);
    }
}
