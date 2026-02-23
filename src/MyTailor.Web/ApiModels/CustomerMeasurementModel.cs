using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace MyTailor.Web.ApiModels
{
    public class CustomerMeasurementCreateViewModel
    {
        public CustomerMeasurementCreateViewModel()
        {
            CustomerMeasurements = new List<CustomerMeasurementCreateValueViewModel>();
        }       
        public int CustomerMeasurementId { get; set; }
        [Required]
        public int CustomerId { get; set; }      
        public List<CustomerMeasurementCreateValueViewModel> CustomerMeasurements { get; set; }
    }

    public class CustomerMeasurementCreateValueViewModel
    {
        [Required]
        public int MeasurementTypeId { get; set; }
        [Required]
        public float MeasurementTypeValue { get; set; }
    }


    public class CustomerMeasurementUpdateViewModel
    {
        public CustomerMeasurementUpdateViewModel()
        {
            CustomerMeasurements = new List<CustomerMeasurementValueUpdateViewModel>();
        }  
        public int CustomerId { get; set; }
        public List<CustomerMeasurementValueUpdateViewModel> CustomerMeasurements { get; set; }
    }

    public class CustomerMeasurementValueUpdateViewModel
    {
        [Required]
        public int CustomerMeasurementId { get; set; }
        [Required]
        public int MeasurementTypeId { get; set; }
        [Required]
        public float MeasurementTypeValue { get; set; }
    }
}
