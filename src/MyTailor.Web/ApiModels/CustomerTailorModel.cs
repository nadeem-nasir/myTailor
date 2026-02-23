using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace MyTailor.Web.ApiModels
{
    public class CustomerTailorViewModel
    {
        [Required]
        public int TailorIdentityUserId { get; set; }

        [Required]
        public int? CustomerId { get; set; }
    }
}
