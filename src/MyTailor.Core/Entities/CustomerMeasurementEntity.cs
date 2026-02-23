using MyTailor.Core.SharedKernel;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace MyTailor.Core.Entities
{
    [Table("CustomerMeasurement")]
    public class CustomerMeasurementEntity : BaseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int CustomerMeasurementId { get; set; }
        public int MeasurementTypeId { get; set; }
        public int CustomerId { get; set; }
        public float MeasurementTypeValue { get; set; }

        [NotMapped]
        public string MeasurementTypeName { get; set; }

    }
}
