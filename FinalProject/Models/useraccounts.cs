using System.ComponentModel.DataAnnotations.Schema;

namespace FinalProject.Models
{

    [Table("useraccounts")]
    public class useraccounts
    {
        public int Id { get; set; }

        public string name { get; set; }

        public string pass { get; set; }

        public string role { get; set; }
    }
}
