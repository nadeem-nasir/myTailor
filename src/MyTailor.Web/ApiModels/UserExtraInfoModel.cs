using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace MyTailor.Web.ApiModels
{
    public class UserExtraInfoViewModel
    {
        [Required]
        public int IdentityUserId { get; set; }

        [MaxLength(50)]
        public string PhoneNumber2 { get; set; }

        [MaxLength(50)]
        public string PhoneNumber3 { get; set; }

        [MaxLength(500)]
        public string StreetName { get; set; }

        [MaxLength(50)]
        public string PostalCode { get; set; }

        //public int? TailorOrderId { get; set; }

        public int? CountryId { get; set; }

        public bool? Sex { get; set; }
    }
}
