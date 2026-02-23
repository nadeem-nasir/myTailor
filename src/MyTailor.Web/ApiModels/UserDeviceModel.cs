using MyTailor.Core.CommonEnums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MyTailor.Web.ApiModels
{
    public class UserDeviceModel
    {
        public int UserDeviceIdLocal { get; set; }
        public string UserDeviceRegistrationId { get; set; }
        public int? IdentityUserId { get; set; }
        public int? UserTypesId { get; set; }
        public string UserDevicePhoneName { get; set; }
        public int? UserId { get; set; }
        public DateTime UserDeviceRegistrationDate { get; set; } = System.DateTime.Now;
        public string UserPhoneNumber { get; set; }
        public int UserDeviceTypeId { get; set; } = (int)UserDeviceType.Andriod;
    }
}
