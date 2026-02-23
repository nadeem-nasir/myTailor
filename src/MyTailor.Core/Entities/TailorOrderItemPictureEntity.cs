using MyTailor.Core.SharedKernel;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace MyTailor.Core.Entities
{
    [Table("TailorOrderItemPicture")]
    public class TailorOrderItemPictureEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int OrderItemPictureId { get; set; }
        public int OrderItemId { get; set; }
        public int OrderId { get; set; }
        public int PictureId { get; set; }
        public string Remarks { get; set; }

    }
}
