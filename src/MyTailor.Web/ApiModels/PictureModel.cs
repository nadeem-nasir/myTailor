using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace MyTailor.Web.ApiModels
{
    public class PictureViewModel
    {
        [Required]
        public int PictureId { get; set; }
        [Required]
        public string PictureMimeType { get; set; }
        [MaxLength(250)]
        public string PictureFilename { get; set; }
        [MaxLength(250)]
        public string OriginalFilename { get; set; }
        [MaxLength(250)]
        public string FileExtension { get; set; }
    }
}
