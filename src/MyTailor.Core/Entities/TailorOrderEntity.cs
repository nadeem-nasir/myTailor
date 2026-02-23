using MyTailor.Core.SharedKernel;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace MyTailor.Core.Entities
{
    [Table("TailorOrder")]
    public class TailorOrderEntity
    {
        public TailorOrderEntity()
        {
            ProductMeasurement = new List<TailorOrderMeasurementEntity>();
        }
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int OrderId { get; set; }
        public int TailorIdentityUserId { get; set; }
        public int CustomerId { get; set; }
        public int ProductId { get; set; }
        public int OrderStatus { get; set; }
        public string Remarks { get; set; }
        public DateTime CreatedDateTime { get; set; } = System.DateTime.UtcNow;
        public DateTime DeliveryDateTime { get; set; } = System.DateTime.UtcNow;

        //new properties for view. not mapped properties 
        public virtual CustomerEntity CustomerInfo { get; set; }
        public virtual ProductEntity ProductInfo { get; set; }
        public virtual TailorOrderStatusTypeEntity OrderStatusInfo { get; set; }
        public virtual List<TailorOrderMeasurementEntity> ProductMeasurement { get; set; }

        [NotMapped]
        public virtual string TailorOrderMeasurementJSON { get; set; }
        [NotMapped]
        public int TotalRows { get; set; }
    }
}

//https://gist.github.com/Lobstrosity/1133111