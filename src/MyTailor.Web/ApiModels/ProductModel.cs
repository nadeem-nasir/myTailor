using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace MyTailor.Web.ApiModels
{
    public class ProductViewModel
    {
        [Required]
        public int ProductId { get; set; }
        [Required]
        [MaxLength(250)]
        public string ProductName { get; set; }
        public bool IsActive { get; set; }
        public int? TailorIdentityUserId { get; set; }
        //public int ProductType { get; set; }
    }
}
