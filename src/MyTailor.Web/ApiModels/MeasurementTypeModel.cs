using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace MyTailor.Web.ApiModels
{
    public class MeasurementTypeViewModel
    {
        [Required]
        public int MeasurementTypeId { get; set; }
        [Required]
        [MaxLength(100)]
        public string MeasurementTypeName { get; set; }
        //public int MeasurementTypeCategory { get; set; }
        public int? TailorIdentityUserId { get; set; }
    }


    
}
