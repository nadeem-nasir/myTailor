using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace MyTailor.Web.ApiModels
{
    public class TailorOrderItemPictureViewModel
    {
        [Required]
        public int OrderItemPictureId { get; set; }
        public int OrderItemId { get; set; }
        public int OrderId { get; set; }
        public int PictureId { get; set; }
        [MaxLength(500)]
        public string Remarks { get; set; }
    }
}
