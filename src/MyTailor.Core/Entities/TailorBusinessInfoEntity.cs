using MyTailor.Core.SharedKernel;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace MyTailor.Core.Entities
{
    [Table("TailorBusinessInfo")]
    public class TailorBusinessInfoEntity :BaseEntity
    {
        [Key]
        public int IdentityUserId { get; set; }

        public string BusinessPhoneNumber2 { get; set; }

        public string BusinessPhoneNumber3 { get; set; }

        public string BusinessName { get; set; }

        public string BusinessStreetAddress { get; set; }

        

        public string BusinessPostCode { get; set; }

        public string BusinessWebsite { get; set; }

        public string BusinessFacebookPage { get; set; }

        public string BusinessDescriptions { get; set; }

        public bool? TravelingTailor { get; set; }

        public bool? HomeAppointment { get; set; }

        public bool? MaleGarments { get; set; }

        public bool? FemaleGarments { get; set; }

        public bool? ChildGarments { get; set; }

        public bool? TailorSex { get; set; }

        //public string Location { get; set; }

        public int? CountryId { get; set; }

        public int? BusinessFrontPictureId { get; set; }

        public int? BusinessInsidePictureId { get; set; }

        public int? WorkSamplePictureId1 { get; set; }

        public int? WorkSamplePictureId2 { get; set; }

        public string BusinessAboutUsText { get; set; }

        public int? BusinessRating { get; set; }

        [NotMapped]
        [DatabaseGenerated (DatabaseGeneratedOption.Computed)]
        public float Latitude { get; set; }
        [NotMapped]
        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public float Longitude { get; set; }
        [NotMapped]
        public float DistanceInKilometers { get; set; }
        [NotMapped]
        public int TotalRows { get; set; }
    }
}
