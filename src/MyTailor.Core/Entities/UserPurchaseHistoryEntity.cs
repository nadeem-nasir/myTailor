using MyTailor.Core.SharedKernel;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace MyTailor.Core.Entities
{
    [Table("UserPurchaseHistory")]
    public class UserPurchaseHistoryEntity : BaseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int UserPurchaseHistoryId { get; set; }
        public int TailorIdentityUserId { get; set; }
        public int ModifiedSuperAdminId { get; set; }
        public DateTime? ModifiedDateTime { get; set; }
        public int ExtensionPeriodInMonth { get; set; }
    }
}
