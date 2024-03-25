using AutoMapper;
using IO.Swagger.Models;
using Microsoft.EntityFrameworkCore;
using WebBackend_2024_Med_System.Data;
using WebBackend_2024_Med_System.Helpers;

namespace WebBackend_2024_Med_System.Services
{
    public interface IDoctorService
    {
        Task<TokenResponse> RegisterDoctorAsync(DoctorRegisterModel model);
        Task<TokenResponse> AuthenticateDoctorAsync(LoginCredentialsModel credentials);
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
                throw new InvalidOperationException("User with this email already exists.");
            }

            var doctor = _mapper.Map<DoctorModel>(model);
            doctor.CreateTime = DateTime.UtcNow;

            _dbContext.Doctors.Add(doctor);
            await _dbContext.SaveChangesAsync();

            var token = new TokenResponse(_jwtService.GenerateToken(new LoginCredentialsModel { Email = model.Email }));

            return token;
        }
    }
}
