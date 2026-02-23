using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace MyTailor.Web.Identity
{
    public class MyTailorIdentityRole : IdentityRole<int>
    {

        [StringLength(250)]
        public string Description { get; set; }
        
        public MyTailorIdentityRole()
        {

        }
        public MyTailorIdentityRole(string roleName) : base(roleName)
        {

        }

        public MyTailorIdentityRole(string roleName, string description) : base(roleName)
        {
            Description = description;
        }


    }
}
