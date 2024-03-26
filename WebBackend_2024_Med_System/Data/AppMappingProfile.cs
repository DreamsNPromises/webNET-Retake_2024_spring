using AutoMapper;
using System;
using WebBackend_2024_Med_System.Models.Doctor;
using WebBackend_2024_Med_System.Models.Patient;

namespace WebBackend_2024_Med_System.Data
{
    public class AppMappingProfile : Profile
    {
        public AppMappingProfile()
        {
            CreateMap<DoctorRegisterModel, DoctorModel>();
            CreateMap<DoctorEditModel, DoctorModel>();

            CreateMap<PatientCreateModel, PatientModel>();
        }
    }
}
