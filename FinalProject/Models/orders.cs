using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;

namespace FinalProject.Models
{
    public class orders
    {

        public int Id { get; set; }

        public string custname { get; set; }

        [BindProperty, DataType(DataType.Date)]

        public DateTime orderdate { get; set; }

        public int total { get; set; }
    }
}
