using MyTailor.Core.SharedKernel;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace MyTailor.Core.Entities
{
    [Table("ProductCategory")]
    public  class ProductCategoryEntity :BaseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ProductCategoryId { get; set; }
        public string ProductCategoryName { get; set; }
    }
}
