using AutoMapper;
using IO.Swagger.Models;
using System;

namespace WebBackend_2024_Med_System.Data
{
    public class AppMappingProfile : Profile
    {
        public AppMappingProfile()
        {
            CreateMap<DoctorRegisterModel, DoctorModel>();
            CreateMap<DoctorEditModel, DoctorModel>();
        }
    }
}
