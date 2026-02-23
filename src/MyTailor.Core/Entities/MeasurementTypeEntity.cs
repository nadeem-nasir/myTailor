using MyTailor.Core.SharedKernel;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace MyTailor.Core.Entities
{
    [Table("MeasurementType")]
    public class MeasurementTypeEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int MeasurementTypeId { get; set; }
        public string MeasurementTypeName { get; set; }
        public int MeasurementTypeCategory { get; set; } = (int)CommonEnums.MeasurementTypeCategory.DefaultMeasurementType ;
        public int? TailorIdentityUserId { get; set; }
        [NotMapped]
        public int TotalRows { get; set; }
    }
}
