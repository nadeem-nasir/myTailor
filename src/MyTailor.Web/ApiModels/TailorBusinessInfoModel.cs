using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace MyTailor.Web.ApiModels
{
    public class TailorBusinessInfoViewModel
    {
        [Required]
        public int IdentityUserId { get; set; }

        [MaxLength(50)]
        public string BusinessPhoneNumber2 { get; set; }

        [MaxLength(50)]
        public string BusinessPhoneNumber3 { get; set; }

        [MaxLength(500)]
        public string BusinessName { get; set; }

        [MaxLength(500)]
        public string BusinessStreetAddress { get; set; }
        //public int? BusinessTailorOrderId { get; set; }

        [MaxLength(50)]
        public string BusinessPostCode { get; set; }

        [MaxLength(250)]
        public string BusinessWebsite { get; set; }

        [MaxLength(250)]
        public string BusinessFacebookPage { get; set; }

        [MaxLength(500)]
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

        [MaxLength(500)]
        public string BusinessAboutUsText { get; set; }

        public int? BusinessRating { get; set; }

        //public double? Latitude { get; set; }
        //public double? Longitude { get; set; }
     
    }
}
