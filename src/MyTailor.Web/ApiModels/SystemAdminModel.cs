using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace MyTailor.Web.ApiModels
{
    public class ExtendUserExpiryDate
    {
        [EmailAddress]
        [Required]
        public string Email { get; set; }
        [Required]
        public int NumberOfMonth { get; set; }
    }
}
