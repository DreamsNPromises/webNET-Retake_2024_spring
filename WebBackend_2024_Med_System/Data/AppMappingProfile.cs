using AutoMapper;
using Microsoft.IdentityModel.Tokens;
using System;
using WebBackend_2024_Med_System.Data.DBTables;
using WebBackend_2024_Med_System.Models.Consultation;
using WebBackend_2024_Med_System.Models.Diagnose;
using WebBackend_2024_Med_System.Models.Doctor;
using WebBackend_2024_Med_System.Models.IcdDiagnosis;
using WebBackend_2024_Med_System.Models.Inspection;
using WebBackend_2024_Med_System.Models.Patient;
using WebBackend_2024_Med_System.Models.Speciality;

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
            CreateMap<Patient, PatientModel>();

            /*            CreateMap<InspectionCreateModel, InspectionModel>();*/
            /*            CreateMap<InspectionCreateModel, Inspection>()
                            .ForMember(dest => dest.Diagnoses, opt => opt.MapFrom(src => src.Diagnoses));*/

            CreateMap<InspectionCreateModel, Inspection>()
                .ForMember(dest => dest.Diagnoses, opt => opt.Ignore())
                .ForMember(dest => dest.Consultations, opt => opt.Ignore());


            CreateMap<Inspection, InspectionPreviewModel>();


            /*            CreateMap<DiagnosisCreateModel, DiagnosisModel>()
                            .ForMember(dest => dest.Code, opt => opt.MapFrom(src => src.IcdDiagnosisId));*/

            CreateMap<DoctorModel, Doctor>();
            CreateMap<Doctor, DoctorModel>();
            CreateMap<ConsultationCreateModel, Consultation>();

            CreateMap<Consultation, InspectionConsultationModel>()
                .ForMember(dest => dest.InspectionId, opt => opt.MapFrom(src => src.Inspection.Id));

            CreateMap<Diagnosis, Icd10RecordModel>()
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.MkbName))
                .ForMember(dest => dest.Code, opt => opt.MapFrom(src => src.MkbCode));

            CreateMap<IcdDiagnosis, Diagnosis>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.ID))
                .ForMember(dest => dest.CreateTime, opt => opt.MapFrom(src => DateTime.UtcNow))
                .ForMember(dest => dest.MkbCode, opt => opt.MapFrom(src => src.MKB_CODE))
                .ForMember(dest => dest.MkbName, opt => opt.MapFrom(src => src.MKB_NAME))
                .ForMember(dest => dest.RecCode, opt => opt.MapFrom(src => src.REC_CODE))
                .ForMember(dest => dest.ParentId, opt => opt.MapFrom(src => src.ID_PARENT));

            CreateMap<Diagnosis, Icd10RecordModel>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.CreateTime, opt => opt.MapFrom(src => src.CreateTime))
                .ForMember(dest => dest.Code, opt => opt.MapFrom(src => src.MkbCode))
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.MkbName));

            CreateMap<InspectionDiagnosis, DiagnosisModel>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.CreateTime, opt => opt.MapFrom(src => src.CreateTime))
                .ForMember(dest => dest.Code, opt => opt.MapFrom(src => src.IcdDiagnosis.MkbCode))
                .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description))
                .ForMember(dest => dest.Type, opt => opt.MapFrom(src => src.Type));

            CreateMap<Comment, CommentModel>()
                .ForMember(dest => dest.AuthorId, opt => opt.MapFrom(src => src.Author.Id))
                .ForMember(dest => dest.Author, opt => opt.MapFrom(src => src.Author.Name))
                .ForMember(dest => dest.ParentId, opt => opt.MapFrom(src => src.Parent != null ? (Guid?)src.Parent.Id : null));

            CreateMap<Speciality, SpecialityModel>()
                .ForMember(dest => dest.CreateTime, opt => opt.MapFrom(src => src.CreateDate));
        }
    }
}
