using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace MedTrack.Models
{
    public class User
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; } = null!;

        [BsonElement("email")]
        public string Email { get; set; } = null!;

        [BsonElement("passwordHash")]
        public string PasswordHash { get; set; } = null!;

        [BsonElement("doctorId")]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? DoctorId { get; set; }

        [BsonElement("role")]
        public string Role { get; set; } = "Doctor";
    }
}