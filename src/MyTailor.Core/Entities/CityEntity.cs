using MyTailor.Core.SharedKernel;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace MyTailor.Core.Entities
{
    [Table("City")]
    public class CityEntity : BaseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int CityId { get; set; }
        public string CityName { get; set; }
        public int CitySortId { get; set; }
        public int? CountryId { get; set; }
        [NotMapped]
        public int TotalRows { get; set; }
    }
}
