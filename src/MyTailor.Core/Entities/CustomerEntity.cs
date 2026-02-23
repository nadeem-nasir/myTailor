using MyTailor.Core.SharedKernel;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;


namespace MyTailor.Core.Entities
{
    [Table("Customer")]
    public class CustomerEntity
    {
        public CustomerEntity()
        {
            CustomerMeasurementEntity = new List<CustomerMeasurementEntity>();
        }
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int CustomerId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string PhoneNumber { get; set; }
        public int CustomerType { get; set; }
        public DateTime CreatedDateTime { get; set; }
        [NotMapped]
        public int TotalRows { get; set; }
        public virtual List<CustomerMeasurementEntity> CustomerMeasurementEntity { get; set; }
    }
}


