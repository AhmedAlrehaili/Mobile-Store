using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc;

namespace FinalProject.Models
{

    public class items
    {
        public int Id { get; set; }

        public string name { get; set; }

        public string description { get; set; }

        public decimal price { get; set; }

        public string discount { get; set; }


        public int category {  get; set; }

        public int quantity { get; set; }

        public string imgfile { get; set; }


    }
}
