namespace WebBackend_2024_Med_System.Models.IcdDiagnosis
{
    public class IcdDiagnosis
    {
        public int ID { get; set; }
        public int ACTUAL { get; set; }
        public string MKB_CODE { get; set; }
        public string MKB_NAME { get; set; }
        public string REC_CODE { get; set; }
        public string ID_PARENT { get; set; }
    }
}
