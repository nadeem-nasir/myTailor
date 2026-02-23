using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace MyTailor.Web.ApiModels
{
    public class CityViewModel
    {
        [Required]
        public int CityId { get; set; }
        [Required]
        [MaxLength(50)]
        public string CityName { get; set; }
        public int CitySortId { get; set; }
        public int? CountryId { get; set; }
    }
}
