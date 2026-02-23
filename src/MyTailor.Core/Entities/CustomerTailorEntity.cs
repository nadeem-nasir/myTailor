using MyTailor.Core.SharedKernel;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace MyTailor.Core.Entities
{
    [Table("CustomerTailor")]
    public class CustomerTailorEntity : BaseEntity
    {
        [Key]
        public int TailorIdentityUserId { get; set; }

        public int? CustomerId { get; set; }
    }
}
