using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace MyTailor.Web.ApiModels
{
    public class TailorOrderItemViewModel
    {
        [Required]
        public int OrderItemId { get; set; }
        public int OrderId { get; set; }
        public int productId { get; set; }
        public int WorkerIdentityUserId { get; set; }
        public int CustomerFamilyMemberId { get; set; }
        public decimal Price { get; set; }

        [MaxLength(500)]
        public string Remarks { get; set; }
    }
}
