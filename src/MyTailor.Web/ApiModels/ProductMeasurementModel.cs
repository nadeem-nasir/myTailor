using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace MyTailor.Web.ApiModels
{
    public class ProductMeasurementViewModel
    {
        [Required]
        public int ProductId { get; set; }
        [Required]
        public int MeasurementTypeId { get; set; }
    }


    public class ProductMeasurementCreateViewModel
    {

        [Required]
        public int ProductId { get; set; }
        [Required]
        public int MeasurementTypeId { get; set; }
        public string MeasurementTypeName { get; set; }
        [Required]      
        public bool IsSelected  { get; set; }
        //public int MeasurementTypeCategory { get; set; }
        public int? TailorIdentityUserId { get; set; }
    }
}
