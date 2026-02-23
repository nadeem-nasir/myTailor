using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace MyTailor.Web.ApiModels
{
    public class TailorOrderStatusTypeViewModel
    {
        [Required]
        public int OrderStatusTypeId { get; set; }
        [Required]
        [MaxLength(100)]
        public string OrderStatusTypeName { get; set; }
    }
}
