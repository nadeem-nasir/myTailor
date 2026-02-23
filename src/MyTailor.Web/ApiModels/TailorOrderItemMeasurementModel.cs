using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace MyTailor.Web.ApiModels
{
    public class TailorOrderItemMeasurementViewModel
    {
        [Required]
        public int OrderItemIdMeasurement { get; set; }
        public int OrderItemId { get; set; }
        public int MeasurementTypeId { get; set; }
        public int MeasurementTypeValue { get; set; }
        public int OrderId { get; set; }
    }
}
