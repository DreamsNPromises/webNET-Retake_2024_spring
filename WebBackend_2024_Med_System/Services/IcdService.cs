using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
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
        public void LoadAndReformatCsv(string filename)
        {
            List<IcdDiagnosis> lines = ReadDiagnosesFromFile(filename);

            Console.WriteLine(JsonConvert.SerializeObject(lines.First()));
            Console.WriteLine(lines.Last().ToString());
        }

        public static List<IcdDiagnosis> ReadDiagnosesFromFile(string filePath)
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
