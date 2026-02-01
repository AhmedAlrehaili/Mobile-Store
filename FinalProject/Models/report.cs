using Microsoft.EntityFrameworkCore;

namespace FinalProject.Models
{
    [Keyless]
    public class report
    {
        public string custname { get; set; }

        public int total { get; set; }
    }
}
