using IO.Swagger.Models;

namespace WebBackend_2024_Med_System.Models.Exception
{
    public class NotFoundException
    {
        public int status { get; set; }

        public string message { get; set; }

        public NotFoundException(int status, string message)
        {
            this.status = status; 
            this.message = message;
        }
    }
}
