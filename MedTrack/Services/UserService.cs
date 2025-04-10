using MedTrack.Models;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using System.IdentityModel.Tokens.Jwt;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;

namespace MedTrack.Services
{
    public class UserService
    {
        private readonly IMongoCollection<User> _usersCollection;
        private readonly IConfiguration _configuration;

        public UserService(IOptions<MongoDBSettings> mongoSettings, IMongoClient mongoClient, IConfiguration configuration)
        {
            var database = mongoClient.GetDatabase(mongoSettings.Value.DatabaseName);
            _usersCollection = database.GetCollection<User>("users");
            _configuration = configuration;
        }
        public async Task<User?> GetByDoctorIdAsync(string doctorId) =>
            await _usersCollection.Find(x => x.DoctorId == doctorId).FirstOrDefaultAsync();
        public async Task<List<User>> GetAsync() =>
            await _usersCollection.Find(_ => true).ToListAsync();
        public async Task<User?> GetAsync(string id) =>
            await _usersCollection.Find(x => x.Id == id).FirstOrDefaultAsync();

        public async Task UpdateAsync(string id, User user) =>
            await _usersCollection.ReplaceOneAsync(x => x.Id == id, user);
        public async Task DeleteAsync(string id) =>
            await _usersCollection.DeleteOneAsync(x => x.Id == id);
        public async Task<User?> GetByIdAsync(string id) =>
            await _usersCollection.Find(x => x.Id == id).FirstOrDefaultAsync();

        public async Task<User?> GetByEmailAsync(string email) =>
            await _usersCollection.Find(x => x.Email == email).FirstOrDefaultAsync();

        public async Task RegisterAsync(string email, string password)
        {
            var existingUser = await GetByEmailAsync(email);
            if (existingUser != null)
                throw new Exception("Пользователь с таким email уже существует");

            var user = new User
            {
                Email = email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(password),
                Role = "Doctor",
                DoctorId = null
            };

            await _usersCollection.InsertOneAsync(user);
        }

        public async Task<string> LoginAsync(string email, string password)
        {
            var user = await GetByEmailAsync(email);
            if (user == null || !BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
                throw new Exception("Неверный email или пароль");
            if (user.DoctorId == null && user.Role != "Admin")
                throw new Exception("Ваш аккаунт еще не привязан к доктору администратором");

            return GenerateJwtToken(user);
        }

        public async Task<List<User>> GetPendingUsersAsync() =>
            await _usersCollection.Find(x => x.DoctorId == null && x.Role == "Doctor").ToListAsync();

        public async Task AssignDoctorAsync(string userId, string doctorId)
        {
            var user = await _usersCollection.Find(x => x.Id == userId).FirstOrDefaultAsync();
            if (user == null)
                throw new Exception("Пользователь не найден");
            if (user.DoctorId != null)
                throw new Exception("Пользователь уже привязан к доктору");

            user.DoctorId = doctorId;
            await _usersCollection.ReplaceOneAsync(x => x.Id == userId, user);
        }

        private string GenerateJwtToken(User user)
        {
            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role)
            };
            var configuration = _configuration["Jwt:Key"];
            if(configuration == null)
                throw new Exception("Ошибка конфигурации");
                
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var expires = DateTime.Now.AddHours(1);

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: expires,
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}