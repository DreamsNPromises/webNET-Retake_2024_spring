using AutoMapper;
using IO.Swagger.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.Design;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Authentication;
using System.Security.Claims;
using WebBackend_2024_Med_System.Data;
using WebBackend_2024_Med_System.Data.DBTables;
using WebBackend_2024_Med_System.Helpers;
using WebBackend_2024_Med_System.Models.Doctor;
using WebBackend_2024_Med_System.Models.Exception;

namespace WebBackend_2024_Med_System.Services
{
    public interface IDoctorService
    {
        Task<TokenResponse> RegisterDoctorAsync(DoctorRegisterModel model);
        Task<TokenResponse> AuthenticateDoctorAsync(LoginCredentialsModel credentials);
        Task<Doctor> GetDoctorByEmailAsync(string doctorId);
        Task UpdateDoctorProfileAsync(DoctorEditModel model, string doctorEmail);
        Task LogoutUser(string token);
    }

    public class DoctorService : IDoctorService
    {
        private readonly ApplicationDBContext _dbContext;
        private readonly IMapper _mapper;
        private readonly JwtService _jwtService;
        private readonly IDictionaryService _dictionaryService;

        public DoctorService(ApplicationDBContext dbContext, IMapper mapper, JwtService jwtService, IDictionaryService dictionaryService)
        {
            _dbContext = dbContext;
            _mapper = mapper;
            _jwtService = jwtService;
            _dictionaryService = dictionaryService;
        }

        public async Task<TokenResponse> AuthenticateDoctorAsync(LoginCredentialsModel credentials)
        {
            var doctor = await _dbContext.Doctors.FirstOrDefaultAsync(d => d.Email == credentials.Email && d.Password == credentials.Password);

            if (doctor == null)
            {
                throw new Exception { Data = { [StatusCodes.Status404NotFound.ToString()] = "Неправильный логин или пароль" } };
            }

            var token = new TokenResponse(_jwtService.GenerateToken(credentials));
            return token;
        }

        public async Task<TokenResponse> RegisterDoctorAsync(DoctorRegisterModel model)
        {
            if (await _dbContext.Doctors.AnyAsync(d => d.Email == model.Email))
            {
                throw new Exception { Data = { [StatusCodes.Status409Conflict.ToString()] = "Доктор с таким email уже существует" } };
            }

            if (!_dictionaryService.SpecialityExists(model.SpecialityId))
            {
                throw new Exception { Data = { [StatusCodes.Status404NotFound.ToString()] = "Специальность с таким ID не найдена" } };
            }

            var speciality = await _dbContext.Specialities.FindAsync(model.SpecialityId);

            CheckBirthDate(model.Birthday);

            var doctor = _mapper.Map<Doctor>(model);
            doctor.CreateTime = DateTime.UtcNow;
            doctor.Speciality = speciality;

            _dbContext.Doctors.Add(doctor);
            await _dbContext.SaveChangesAsync();

            var token = new TokenResponse(_jwtService.GenerateToken(new LoginCredentialsModel { Email = model.Email }));

            return token;
        }

        public async Task UpdateDoctorProfileAsync(DoctorEditModel model, string doctorEmail)
        {
            var doctor = await _dbContext.Doctors.FirstOrDefaultAsync(d => d.Email == doctorEmail);

            Console.WriteLine(doctorEmail);

            if (doctor == null)
            {
                throw new Exception { Data = { [StatusCodes.Status404NotFound.ToString()] = "Доктор не найден" } };
            }

            CheckBirthDate(model.Birthday);

            doctor.Name = model.Name;
            doctor.Birthday = model.Birthday;
            doctor.Gender = model.Gender;
            doctor.Phone = model.Phone;

            await _dbContext.SaveChangesAsync();
        }

        public async Task<Doctor> GetDoctorByEmailAsync(string doctorEmail)
        {
            var doctor = await _dbContext.Doctors.FirstOrDefaultAsync(d => d.Email == doctorEmail);

            if (doctor == null)
            {
                throw new Exception { Data = { [StatusCodes.Status404NotFound.ToString()] = "Доктор с таким Email не найден" } };
            }

            return doctor;
        }

        public async Task LogoutUser(string token)
        {
            var alreadyExistsToken = await _dbContext.InvalidTokens.FirstOrDefaultAsync(x => x.InvalidToken == token);

            if (alreadyExistsToken == null)
            {
                var handler = new JwtSecurityTokenHandler();
                var expiredDate = handler.ReadJwtToken(token).ValidTo;

                _dbContext.InvalidTokens.Add(new Token { InvalidToken = token, ExpiredDate = expiredDate });

                await _dbContext.SaveChangesAsync();
            }
            else
            {
                throw new Exception { Data = { [StatusCodes.Status404NotFound.ToString()] = "Токен уже невалиден" } };
            }
        }

        private bool isDoctorExist(string email)
        {
            return _dbContext.Doctors.SingleOrDefault(u => u.Email == email) != null;
        }

        private static void CheckBirthDate(DateTime? birthDate)
        {
            if (birthDate == null || birthDate <= DateTime.Now) 
                return;

            throw new Exception { Data = { [StatusCodes.Status400BadRequest.ToString()] = "Дата рождения не может быть в будущем" } };
        }
    }
}
