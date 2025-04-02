using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson;

namespace MedTrack.Models
{
    public class Doctor
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; } = null!;

        [BsonElement("name")]
        public string Name { get; set; } = null!;

        [BsonElement("specialization")]
        public string Specialization { get; set; } = null!;

        [BsonElement("phone")]
        public string Phone { get; set; } = null!;

        [BsonElement("email")]
        public string Email { get; set; } = null!;

        [BsonElement("department")]
        public string Department { get; set; } = null!;
    }
}
