using AutoMapper;
using IO.Swagger.Models;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using WebBackend_2024_Med_System.Data;
using WebBackend_2024_Med_System.Helpers;

namespace WebBackend_2024_Med_System.Services
{
    public interface IDoctorService
    {
        Task<TokenResponse> RegisterDoctorAsync(DoctorRegisterModel model);
        Task<TokenResponse> AuthenticateDoctorAsync(LoginCredentialsModel credentials);
        Task<DoctorModel> GetDoctorByIdAsync(string doctorId);
    }

    public class DoctorService : IDoctorService
    {
        private readonly ApplicationDBContext _dbContext;
        private readonly IMapper _mapper;
        private readonly JwtService _jwtService;

        public DoctorService(ApplicationDBContext dbContext, IMapper mapper, JwtService jwtService)
        {
            _dbContext = dbContext;
            _mapper = mapper;
            _jwtService = jwtService;
        }

        public async Task<TokenResponse> AuthenticateDoctorAsync(LoginCredentialsModel credentials)
        {
            var doctor = await _dbContext.Doctors.FirstOrDefaultAsync(d => d.Email == credentials.Email && d.Password == credentials.Password);

            if (doctor == null)
            {
                return null;
            }

            var token = new TokenResponse(_jwtService.GenerateToken(credentials));
            return token;
        }

        public async Task<TokenResponse> RegisterDoctorAsync(DoctorRegisterModel model)
        {
            if (await _dbContext.Doctors.AnyAsync(d => d.Email == model.Email))
            {
                return null;
            }

            var doctor = _mapper.Map<DoctorModel>(model);
            doctor.CreateTime = DateTime.UtcNow;

            _dbContext.Doctors.Add(doctor);
            await _dbContext.SaveChangesAsync();

            var token = new TokenResponse(_jwtService.GenerateToken(new LoginCredentialsModel { Email = model.Email }));

            return token;
        }

        public async Task<DoctorEditModel> UpdateDoctorProfileAsync(Guid doctorId, DoctorEditModel model)
        {
            var doctor = await _dbContext.Doctors.FindAsync(doctorId);

            if (doctor == null)
            {
                return null;
            }

            // Обновление данных профиля
            doctor.Name = model.Name;
            doctor.Birthday = model.Birthday;
            doctor.Gender = model.Gender;
            doctor.Phone = model.Phone;

            // Сохранение изменений в БД
            await _dbContext.SaveChangesAsync();

            // Используйте AutoMapper для преобразования DoctorModel в DoctorResponse
            var updatedDoctorResponse = _mapper.Map<DoctorEditModel>(doctor);

            return updatedDoctorResponse;
        }

        public async Task<DoctorModel> GetDoctorByIdAsync(string userEmail)
        {
            var doctor = await _dbContext.Doctors.FirstOrDefaultAsync(d => d.Email == userEmail);

            return doctor;
        }

        private bool isDoctorExist(string email)
        {
            return _dbContext.Doctors.SingleOrDefault(u => u.Email == email) != null;
        }
    }
}
