using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace MyTailor.Web.ApiModels
{
    public class TailorWorkerViewModel
    {
        [Required]
        public int WorkerIdentityUserId { get; set; }

        [Required]
        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string Email { get; set; }

        [MaxLength(50)]
        public string PhoneNumber1 { get; set; }

        [MaxLength(50)]
        public string PhoneNumber2 { get; set; }

        public DateTime? CreatedDateTime { get; set; }

        public int? TailorIdentityUserId { get; set; }
    }
}
