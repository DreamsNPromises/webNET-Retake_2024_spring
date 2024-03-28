using AutoMapper;
using IO.Swagger.Models;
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

            CreateMap<InspectionCreateModel, InspectionModel>();
        }
    }
}
