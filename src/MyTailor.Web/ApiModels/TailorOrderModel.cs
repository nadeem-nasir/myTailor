using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace MyTailor.Web.ApiModels
{
    #region View model 
    //using when get the orders and its details 
    public class TailorOrderViewModel
    {
        public TailorOrderViewModel()
        {
            ProductMeasurement = new List<TailorOrderMeasurementCreateViewModel>();
        }
        [Required]
        public int OrderId { get; set; }
        public int TailorIdentityUserId { get; set; }
        public int CustomerId { get; set; }
        public int OrderStatus { get; set; }
        public int ProductId { get; set; }
        [MaxLength(500)]
        public string Remarks { get; set; }
        public DateTime CreatedDateTime { get; set; } = System.DateTime.UtcNow;
        public DateTime DeliveryDateTime { get; set; } = System.DateTime.UtcNow;
       
        //navigation properties 
        public virtual CustomerViewModel CustomerInfo { get; set; }
        public virtual ProductViewModel ProductInfo { get; set; }
        public virtual TailorOrderStatusTypeViewModel OrderStatusInfo { get; set; }
        public virtual List<TailorOrderMeasurementCreateViewModel> ProductMeasurement { get; set; }      
        //public int TotalRows { get; set; }
    }
    #endregion

    //Using when creating order with measurement. without order items 
    #region Order Create with measurement 
    public class TailorOrderCreateViewModel
    {
        public TailorOrderCreateViewModel()
        {
            ProductMeasurement = new List<TailorOrderMeasurementCreateViewModel>();
        }
        [Required]
        public int OrderId { get; set; }
        public int TailorIdentityUserId { get; set; }
        public int CustomerId { get; set; }
        public int OrderStatus { get; set; }
        public int ProductId { get; set; }
        [MaxLength(500)]
        public string Remarks { get; set; }
        public DateTime CreatedDateTime { get; set; } = System.DateTime.UtcNow;
        public DateTime DeliveryDateTime { get; set; } = System.DateTime.UtcNow;
        public List<TailorOrderMeasurementCreateViewModel> ProductMeasurement { get; set; }
    }

    public class TailorOrderMeasurementCreateViewModel
    {
        [Required]
        public int MeasurementTypeId { get; set; }
        [Required]
        public float MeasurementTypeValue { get; set; }
        public string MeasurementTypeName { get; set; }
        //edit 
        public int OrderMeasurementId { get; set; } 
        public int OrderId { get; set; } 
        
    }

    public class TailorOrderMeasurementUpdateViewModel
    {
        [Required]
        public int MeasurementTypeId { get; set; }
        [Required]
        public float MeasurementTypeValue { get; set; }
        //edit 
        public int OrderMeasurementId { get; set; }
          
    }

    #endregion
    //using when create new order  with order items 

    #region Create Model 
    public class TailorOrderCreateOrUpdateViewModel
    {
        public int OrderId { get; set; }
        public TailorOrderCreateOrUpdateViewModel()
        {
            TailorOrderItems = new List<TailorOrderItemCreateOrUpdateViewModel>();
        }
        [Required]
        public int CustomerId { get; set; }
        public int TailorIdentityUserId { get; set; }
        [MaxLength(500)]
        public string Remarks { get; set; }
        public DateTime DeliveryDateTime { get; set; } = System.DateTime.UtcNow;
        public List<TailorOrderItemCreateOrUpdateViewModel> TailorOrderItems { get; set; }   
    }

    public class TailorOrderItemCreateOrUpdateViewModel
    {    
        public TailorOrderItemCreateOrUpdateViewModel()
        {
            TailorOrderItemMeasurements = new List<TailorOrderItemMeasurementCreateOrUpdateViewModel>();
        }
        public int TailorIdentityUserId { get; set; }
        public int OrderItemId { get; set; }
        public int OrderId { get; set; }
        [Required]
        public int ProductId { get; set; }
        public int? WorkerIdentityUserId { get; set; }
        public int? CustomerFamilyMemberId { get; set; }
        public float Price { get; set; }
        public string Remarks { get; set; }
        public List<TailorOrderItemMeasurementCreateOrUpdateViewModel> TailorOrderItemMeasurements { get; set; }
    }
    public class TailorOrderItemMeasurementCreateOrUpdateViewModel
    {       //in edit 
        public int OrderItemIdMeasurement { get; set; }
        public int OrderItemId { get; set; }
        public int OrderId { get; set; }
        //in edit properties 
        [Required]
        public int MeasurementTypeId { get; set; }
        [Required]
        public float MeasurementTypeValue { get; set; }
    }
    #endregion
}
