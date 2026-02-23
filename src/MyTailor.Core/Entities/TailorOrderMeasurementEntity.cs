using MyTailor.Core.SharedKernel;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace MyTailor.Core.Entities
{
    [Table("TailorOrderMeasurement")]
    public class TailorOrderMeasurementEntity : BaseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int OrderMeasurementId { get; set; }
        public int OrderId { get; set; }
        public int MeasurementTypeId { get; set; }
        public float MeasurementTypeValue { get; set; }

        [NotMapped]
        public string MeasurementTypeName { get; set; }
        [NotMapped]
        public int TotalRows { get; set; }
    }
}
