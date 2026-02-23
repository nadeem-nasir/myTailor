using Microsoft.Extensions.DependencyInjection;
using MyTailor.Core.RepositoryInterfaces;
using MyTailor.Infrastructure.Repository;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyTailor.Infrastructure.Extensions
{
    public static class MyTailorRepositoryExtension
    {
        public static IServiceCollection AddMyTailorRepositoryExtension(this IServiceCollection services)
        {
            //Repository

            services.AddTransient<ICountryRepository, CountryRepository>();
            services.AddTransient<ICityRepository, CityRepository>();

            //Customer
            services.AddTransient<ICustomerRepository, CustomerRepository>();

            //CustomerMeasurementRepository
            services.AddTransient<ICustomerMeasurementRepository, CustomerMeasurementRepository>();

            //CustomerFamilyMember
            services.AddTransient<ICustomerFamilyMemberRepository, CustomerFamilyMemberRepository>();

            //CustomerMeasurementRepository

            services.AddTransient<ICustomerMeasurementRepository, CustomerMeasurementRepository>();

            //MeasurementTypeRepository
            services.AddTransient<IMeasurementTypeRepository, MeasurementTypeRepository>();

            //picture
            services.AddTransient<IPictureRepository, PictureRepository>();

            //ProductCategoryRepository
            services.AddTransient<IProductCategoryRepository, ProductCategoryRepository>();

            //ProductMeasurementRepository
            services.AddTransient<IProductMeasurementRepository, ProductMeasurementRepository>();

            //ProductRepository

            services.AddTransient<IProductRepository, ProductRepository>();

            //TailorBusinessInfoRepository

            services.AddTransient<ITailorBusinessInfoRepository, TailorBusinessInfoRepository>();

            //TailorOrderStatusTypeRepository

            services.AddTransient<ITailorOrderStatusTypeRepository, TailorOrderStatusTypeRepository>();

            //TailorWorkerRepository

            services.AddTransient<ITailorWorkerRepository, TailorWorkerRepository>();

            //UserExtraInfoRepository

            services.AddTransient<IUserExtraInfoRepository, UserExtraInfoRepository>();

            //CustomerTailorRepository

            services.AddTransient<ICustomerTailorRepository, CustomerTailorRepository>();

            //TailorOrderItemMeasurementRepository
            services.AddTransient<ITailorOrderItemMeasurementRepository, TailorOrderItemMeasurementRepository>();
            //TailorOrderItemPictureRepository
            services.AddTransient<ITailorOrderItemPictureRepository, TailorOrderItemPictureRepository>();
            //TailorOrderItemRepository
            services.AddTransient<ITailorOrderItemRepository, TailorOrderItemRepository>();

            //TailorOrderRepository
            services.AddTransient<ITailorOrderRepository, TailorOrderRepository>();

            //TailorOrderMeasurement
            services.AddTransient<ITailorOrderMeasurementRepository, TailorOrderMeasurementRepository>();
            //
            services.AddTransient<IUserDeviceRepository, UserDeviceRepository>();

            //Product country 
            services.AddTransient<IProductCountryRepository, ProductCountryRepository>();

            //UserPurchaseHistoryRepository
            services.AddTransient<IUserPurchaseHistoryRepository, UserPurchaseHistoryRepository>();

            return services;
        }
    }
}
    
