using MyTailor.Core.SharedKernel;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace MyTailor.Core.Entities
{
    [Table("ProductMeasurement")]
    public class ProductMeasurementEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ProductId { get; set; }
        public int MeasurementTypeId { get; set; }
        public int? SortById { get; set; }
    }


    public class ProductMeasurementViewModel
    {
        public ProductMeasurementViewModel()
        {
            ProductMeasurement = new List<ProductMeasurementDetailViewModel>();
        }
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public virtual List<ProductMeasurementDetailViewModel> ProductMeasurement { get; set; }
    }

    public class ProductMeasurementDetailViewModel
    {
        public int MeasurementTypeId { get; set; }
        public string MeasurementTypeName { get; set; }
        public float MeasurementTypeValue { get; set; }
    }
}
