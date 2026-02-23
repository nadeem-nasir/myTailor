using MyTailor.Core.SharedKernel;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;


namespace MyTailor.Core.Entities
{
    [Table("CustomerFamilyMember")]
    public class CustomerFamilyMemberEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int CustomerFamilyMemberId { get; set; }
        public int CustomerId { get; set; }
        public string FamilyMemberName { get; set; }
        public int IdentityUserId { get; set; }

    }
}
