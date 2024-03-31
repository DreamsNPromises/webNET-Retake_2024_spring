using AutoMapper;
using System;
using WebBackend_2024_Med_System.Data.DBTables;
using WebBackend_2024_Med_System.Models.Consultation;
using WebBackend_2024_Med_System.Models.Diagnose;
using WebBackend_2024_Med_System.Models.Doctor;
using WebBackend_2024_Med_System.Models.Inspection;
using WebBackend_2024_Med_System.Models.Patient;

namespace WebBackend_2024_Med_System.Data
{
    public class AppMappingProfile : Profile
    {
        public AppMappingProfile()
        {
            CreateMap<DoctorRegisterModel, Doctor>();
            CreateMap<Doctor, DoctorModel>();


            CreateMap<DoctorEditModel, DoctorModel>();

            CreateMap<PatientCreateModel, Patient>();

            CreateMap<InspectionCreateModel, InspectionModel>();

/*            CreateMap<DiagnosisCreateModel, DiagnosisModel>()
                .ForMember(dest => dest.Code, opt => opt.MapFrom(src => src.IcdDiagnosisId));*/

            CreateMap<DiagnosisCreateModel, InspectionDiagnosis>();

            CreateMap<DoctorModel, Doctor>();
            CreateMap<Doctor, DoctorModel>();
            CreateMap<ConsultationCreateModel, Consultation>();
        }
    }
}
