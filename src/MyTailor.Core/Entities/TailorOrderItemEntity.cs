using MyTailor.Core.SharedKernel;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
namespace MyTailor.Core.Entities
{
    [Table("TailorOrderItem")]
    public class TailorOrderItemEntity
    {
        public TailorOrderItemEntity()
        {
            TailorOrderItemMeasurements = new List<TailorOrderItemMeasurementEntity>();
        }
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int OrderItemId { get; set; }
        public int OrderId { get; set; }
        public int productId { get; set; }
        public int? WorkerIdentityUserId { get; set; }
        public int? CustomerFamilyMemberId { get; set; }
        public float Price { get; set; }
        public string Remarks { get; set; }
        public virtual List<TailorOrderItemMeasurementEntity> TailorOrderItemMeasurements { get; set; }
    }
}
