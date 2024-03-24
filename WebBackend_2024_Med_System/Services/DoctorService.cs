using AutoMapper;
using IO.Swagger.Models;
using WebBackend_2024_Med_System.Data;

namespace WebBackend_2024_Med_System.Services
{
    public interface IDoctorService
    {
        Task<DoctorModel> RegisterDoctorAsync(DoctorRegisterModel model);
    }

    public class DoctorService : IDoctorService
    {
        private readonly ApplicationDBContext _dbContext;
        private readonly IMapper _mapper;

        public DoctorService(ApplicationDBContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }

        public async Task<DoctorModel> RegisterDoctorAsync(DoctorRegisterModel model)
        {

/*          var doctor = new DoctorModel
            {
                Name = model.Name,
                Password = model.Password,
                Email = model.Email,
                Birthday = model.Birthday,
                Gender = model.Gender,
                Phone = model.Phone,
            };*/

            var doctor = _mapper.Map<DoctorModel>(model);
            doctor.CreateTime = DateTime.UtcNow;

            _dbContext.Doctors.Add(doctor);
            await _dbContext.SaveChangesAsync();

            Console.WriteLine(doctor);

            return doctor;
        }
    }
}
