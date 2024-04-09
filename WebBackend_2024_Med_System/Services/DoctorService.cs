using AutoMapper;
using IO.Swagger.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.Design;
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
            //Возможно переделать вывод ошибок в TokenResponse
            if (await _dbContext.Doctors.AnyAsync(d => d.Email == model.Email))
            {
                throw new InvalidCredentialException("This Email already taken");
            }
            /*
                        if (!_dictionaryService.SpecialityExists(model.SpecialityId))
                        {
                            var notFoundException = new NotFoundException(404, "Invalid speciality ID");
                            return new ObjectResult(notFoundException)
                            {
                                StatusCode = notFoundException.status
                            };
                        }*/

            var speciality = await _dbContext.Specialities.FindAsync(model.SpecialityId);

            var doctor = _mapper.Map<Doctor>(model);
            doctor.CreateTime = DateTime.UtcNow;
            doctor.Speciality = speciality;

            _dbContext.Doctors.Add(doctor);
            await _dbContext.SaveChangesAsync();

            var token = new TokenResponse(_jwtService.GenerateToken(new LoginCredentialsModel { Email = model.Email }));

            //return new OkObjectResult(token);

            return token;
        }

        public async Task<DoctorEditModel> UpdateDoctorProfileAsync(Guid doctorId, DoctorEditModel model)
        {
            var doctor = await _dbContext.Doctors.FindAsync(doctorId);

            if (doctor == null)
            {
                return null;
            }

            doctor.Name = model.Name;
            doctor.Birthday = model.Birthday;
            doctor.Gender = model.Gender;
            doctor.Phone = model.Phone;

            await _dbContext.SaveChangesAsync();

            var updatedDoctorResponse = _mapper.Map<DoctorEditModel>(doctor);

            return updatedDoctorResponse;
        }

        public async Task<Doctor> GetDoctorByEmailAsync(string doctorEmail)
        {
            var doctor = await _dbContext.Doctors.FirstOrDefaultAsync(d => d.Email == doctorEmail);

            if (doctor == null)
            {
                return null;
            }

            return doctor;
        }

        private bool isDoctorExist(string email)
        {
            return _dbContext.Doctors.SingleOrDefault(u => u.Email == email) != null;
        }
    }
}
