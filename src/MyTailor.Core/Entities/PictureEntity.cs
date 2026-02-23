using MyTailor.Core.SharedKernel;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace MyTailor.Core.Entities
{
    [Table("Picture")]
    public class PictureEntity : BaseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int PictureId { get; set; }
        public string PictureMimeType { get; set; }
        public string PictureFilename { get; set; }
        public string OriginalFilename { get; set; }
        public string FileExtension { get; set; }
    }
}
