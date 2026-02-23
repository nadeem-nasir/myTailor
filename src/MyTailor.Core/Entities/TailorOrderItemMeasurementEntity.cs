using MyTailor.Core.SharedKernel;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace MyTailor.Core.Entities
{
    [Table("TailorOrderItemMeasurement")]
    public class TailorOrderItemMeasurementEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int OrderItemIdMeasurement { get; set; }
        public int OrderItemId { get; set; }
        public int MeasurementTypeId { get; set; }
        public float MeasurementTypeValue { get; set; }
        public int OrderId { get; set; }
    }
}
