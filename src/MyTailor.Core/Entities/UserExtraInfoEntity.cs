using MyTailor.Core.SharedKernel;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace MyTailor.Core.Entities
{
    [Table("UserExtraInfo")]
    public class UserExtraInfoEntity : BaseEntity
    {
        [Key]
        public int IdentityUserId { get; set; }

        public string PhoneNumber2 { get; set; }

        public string PhoneNumber3 { get; set; }

        public string StreetName { get; set; }

        public string PostalCode { get; set; }

       

        public int? CountryId { get; set; }

        public bool? Sex { get; set; }
        public int CityId { get; set; }

    }
}
