using MyTailor.Core.SharedKernel;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace MyTailor.Core.Entities
{
    [Table("Product")]
    public class ProductEntity: BaseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public bool IsActive { get; set; }
        public int ProductType { get; set; } = (int)CommonEnums.ProductType.DefaultProduct;
        public int? TailorIdentityUserId { get; set; }
        [NotMapped]
        public int TotalRows { get; set; }
        [NotMapped]
        public int CountryId { get; set; }
    }
}
