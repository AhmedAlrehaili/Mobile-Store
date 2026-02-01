using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FinalProject.Models
{
    [Table("customer")]
    public class customer
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string name { get; set; }

        [Required, EmailAddress, StringLength(150)]
        public string email { get; set; }

        [StringLength(100)]
        public string job { get; set; }

        // matches your BIT insert idea
        public bool married { get; set; }

        [StringLength(20)]
        public string gender { get; set; }

        [StringLength(150)]
        public string location { get; set; }
    }
}
