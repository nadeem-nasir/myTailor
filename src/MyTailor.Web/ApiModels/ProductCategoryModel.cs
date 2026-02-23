using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace MyTailor.Web.ApiModels
{
    public class ProductCategoryViewModel
    {

        [Required]
        public int ProductCategoryId { get; set; }
        [Required]
        [MaxLength(250)]
        public string ProductCategoryName { get; set; }
    }
}
