using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MyTailor.Web.ApiModels
{
    public class CurrentUserInfoViewModel
    {
        public string CurrentUserFirstName { get; set; }
        public string CurrentUserLastName { get; set; }
        public string CurrentUserUsername { get; set; }
        public string CurrentUserEmail { get; set; }
        public string CurrentUserPhoneNumber1 { get; set; }
        public string CurrentUserPhoneNumber2 { get; set; }
        public string CurrentUserExpiryDateTime { get; set; }
        public bool CurrentUserIsTailor { get; set; }
        public bool CurrentUserIsTailorworker { get; set; }
        public bool CurrentUserIsUser { get; set; }
        public bool CurrentUserIsAdmin { get; set; }
    }
}


