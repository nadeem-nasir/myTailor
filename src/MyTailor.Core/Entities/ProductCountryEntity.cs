using MyTailor.Core.SharedKernel;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace MyTailor.Core.Entities
{
    [Table("ProductCountry")]
    public class ProductCountryEntity :BaseEntity
    {

        public int CountryId { get; set; }
        public int ProductId { get; set; }
    }
}
