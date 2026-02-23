using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace MyTailor.Web.ApiModels
{
    
    public class CountryViewModel
    {
        [Required]
        public int CountryId { get; set; }
        [Required]
        [MaxLength(200)]
        public string Name { get; set; }
        public string TwoLetterIsoCode { get; set; }
        public string ThreeLetterIsoCode { get; set; }
        public string NumericIsoCode { get; set; }
        public string SubjectToVat { get; set; }
        public DateTime Published { get; set; }
        public int SortOrder { get; set; }
    }

    /*More models for create or update only if needed */
}
