using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using WebBackend_2024_Med_System.Data;
using WebBackend_2024_Med_System.Data.DBTables;
using WebBackend_2024_Med_System.Models.IcdDiagnosis;

namespace WebBackend_2024_Med_System.Services
{

    public interface IIcdService
    {
        void LoadAndReformatCsv(string filename);
    }

    public class IcdService : IIcdService
    {
        private readonly ApplicationDBContext _dbContext;
        private readonly IMapper _mapper;

        public IcdService(ApplicationDBContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }

        public void LoadAndReformatCsv(string filename)
        {
            List<IcdDiagnosis> lines = ReadDiagnosesFromFile(filename);
        }

        public List<IcdDiagnosis> ReadDiagnosesFromFile(string filePath)
        {
            List<IcdDiagnosis> diagnoses = new List<IcdDiagnosis>();

            try
            {
                if (File.Exists(filePath))
                {
                    string jsonContent = File.ReadAllText(filePath);
                    var jsonObject = JObject.Parse(jsonContent);
                    var records = jsonObject["records"];

                    diagnoses = JsonConvert.DeserializeObject<List<IcdDiagnosis>>(records.ToString());

                    if (diagnoses.Count != _dbContext.Diagnoses.Count())
                    {
                        foreach (var diagnosis in diagnoses)
                        {
                            if (!_dbContext.Diagnoses.Any(d => d.MkbCode == diagnosis.MKB_CODE))
                            {
                                var diagnosisEntity = _mapper.Map<Diagnosis>(diagnosis);

                                var rootDiagnosis = diagnoses.FirstOrDefault(d => d.ID == diagnosis.ID_PARENT);

                                if (rootDiagnosis != null)
                                {
                                    diagnosisEntity.RootCode = rootDiagnosis.MKB_CODE;
                                }

                                _dbContext.Diagnoses.Add(diagnosisEntity);
                            }
                        }
                        _dbContext.SaveChanges();
                    }
                }
                else
                {
                    Console.WriteLine("Файл не найден");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при чтении файла: {ex.Message}");
            }

            return diagnoses;
        }
    }
}
