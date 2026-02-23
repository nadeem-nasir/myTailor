using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace MyTailor.Web.ApiModels
{
    public class CustomerFamilyMemberViewModel
    {
        [Required]
        public int CustomerFamilyMemberId { get; set; }
        [Required]
        public int CustomerId { get; set; }
        [Required]
        [MaxLength(250)]
        public string FamilyMemberName { get; set; }
        public int IdentityUserId { get; set; }
    }
}
