using MedTrack.Models;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace MedTrack.Services
{
    public class AppointmentService
    {
        private readonly IMongoCollection<Appointment> _appointmentsCollection;

        public AppointmentService(IOptions<MongoDBSettings> mongoSettings, IMongoClient mongoClient)
        {
            var database = mongoClient.GetDatabase(mongoSettings.Value.DatabaseName);
            _appointmentsCollection = database.GetCollection<Appointment>("appointments");
        }

        public async Task<List<Appointment>> GetAsync() =>
            await _appointmentsCollection.Find(_ => true).ToListAsync();

        public async Task<Appointment?> GetAsync(string id) =>
            await _appointmentsCollection.Find(x => x.Id == id).FirstOrDefaultAsync();

        public async Task CreateAsync(Appointment appointment) =>
            await _appointmentsCollection.InsertOneAsync(appointment);

        public async Task UpdateAsync(string id, Appointment appointment) =>
            await _appointmentsCollection.ReplaceOneAsync(x => x.Id == id, appointment);

        public async Task RemoveAsync(string id) =>
            await _appointmentsCollection.DeleteOneAsync(x => x.Id == id);
    }
}
