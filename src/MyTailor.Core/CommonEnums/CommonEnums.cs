using System;
using System.Collections.Generic;
using System.Text;

namespace MyTailor.Core.CommonEnums
{
    public enum UserTypes
    {
        Admin = 1,
        Superadmin = 2,
        Tailor = 3,
        Tailorworker= 4,
        User = 5        
    }

    public enum ProductType
    {
        DefaultProduct = 1,
        TailorSpecificProduct = 2
    }

    public enum MeasurementTypeCategory
    {
        DefaultMeasurementType = 1,
        TailorSpecificMeasurementType = 2
    }
    public enum TailorOrderStatusType
    {
         Received = 1, 
         Ongoing = 2,
         Completed = 3,
         Closed = 4
    }

    public enum CustomerSexOrCustomerType
    {
        Male = 1, 
        Female = 2
    }

    public enum UserDeviceType
    {
        Andriod = 1,
        Iphone = 2
    }
}
