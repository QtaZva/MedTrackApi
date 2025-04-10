using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson;

namespace MedTrack.Models
{
    public class Appointment
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; } = null!;

        [BsonElement("patientId")]
        [BsonRepresentation(BsonType.ObjectId)]
        public string PatientId { get; set; } = null!;

        [BsonElement("doctorId")]
        [BsonRepresentation(BsonType.ObjectId)]
        public string DoctorId { get; set; } = null!;

        [BsonElement("date")]
        public DateTime Date { get; set; }

        [BsonElement("status")]
        public string Status { get; set; } = null!;
        [BsonElement("result")]
        public string Result { get; set; } = null!;
    }
}
