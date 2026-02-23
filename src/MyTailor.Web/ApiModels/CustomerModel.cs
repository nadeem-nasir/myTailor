using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace MyTailor.Web.ApiModels
{
    public class CustomerViewModel
    {
        [Required]
        public int CustomerId { get; set; }
        [MaxLength(100)]
        public string FirstName { get; set; }
        [MaxLength(100)]
        public string LastName { get; set; }
        public string PhoneNumber { get; set; }
        public int CustomerType { get; set; }
        //public DateTime CreatedDateTime { get; set; }
        public int TailorIdentityUserId { get; set; }
    }


}
