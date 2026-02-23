using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using model = MyTailor.Web.ApiModels;
using entity = MyTailor.Core.Entities;

namespace MyTailor.Web.Mapper
{
    public class MapperProfile : Profile
    {
        public MapperProfile()
        {
            //Country
            CreateMap<model.CountryViewModel, entity.CountryEntity>();
            CreateMap<entity.CountryEntity,  model.CountryViewModel>();

            //City
            CreateMap<model.CityViewModel, entity.CityEntity>();
            CreateMap<entity.CityEntity, model.CityViewModel>();

            //CustomerFamilyMemberViewModel
            CreateMap<model.CustomerFamilyMemberViewModel, entity.CustomerFamilyMemberEntity>();
            CreateMap<entity.CustomerFamilyMemberEntity, model.CustomerFamilyMemberViewModel>();

            //CustomerMeasurementModel
            CreateMap<model.CustomerMeasurementCreateViewModel, entity.CustomerMeasurementEntity>();

            //CustomerTailorViewModel
            CreateMap<model.CustomerTailorViewModel, entity.CustomerTailorEntity>();
            CreateMap<model.CustomerViewModel, entity.CustomerEntity>();
            CreateMap<entity.CustomerEntity, model.CustomerViewModel>();
            //MeasurementTypeViewModel
            CreateMap<model.MeasurementTypeViewModel, entity.MeasurementTypeEntity>();

            //PictureViewModel
            CreateMap<model.PictureViewModel, entity.PictureEntity>();

            //ProductCategoryModel ProductCategoryViewModel
            CreateMap<model.ProductCategoryViewModel, entity.ProductCategoryEntity>();

            //ProductMeasurementViewModel
            CreateMap<model.ProductMeasurementViewModel, entity.ProductMeasurementEntity>();


            CreateMap<entity.MeasurementTypeEntity, model.ProductMeasurementCreateViewModel>();//.ReverseMap();
            
            CreateMap<model.ProductMeasurementCreateViewModel, entity.ProductMeasurementEntity>();//.ReverseMap();

            //CreateMap<TSource, TDestination>();
            //ProductViewModel
            CreateMap<model.ProductViewModel, entity.ProductEntity>();
            //TailorBusinessInfoModel
            CreateMap<model.TailorBusinessInfoViewModel, entity.TailorBusinessInfoEntity>();
           
            
            //TailorOrderItemMeasurementModel           
            CreateMap<model.TailorOrderItemMeasurementViewModel, entity.TailorOrderItemMeasurementEntity>();
            //TailorOrderItemViewModel
            CreateMap<model.TailorOrderItemViewModel, entity.TailorOrderItemEntity>();

            //TailorOrderItemPictureViewModel
            CreateMap<model.TailorOrderItemPictureViewModel, entity.TailorOrderItemPictureEntity>();

            //TailorOrderViewModel
            CreateMap<model.TailorOrderViewModel, entity.TailorOrderEntity>();

            //New order create view model 
            CreateMap<model.TailorOrderCreateOrUpdateViewModel, entity.TailorOrderEntity>();
            CreateMap<model.TailorOrderItemCreateOrUpdateViewModel, entity.TailorOrderItemEntity> ();
            CreateMap<model.TailorOrderItemMeasurementCreateOrUpdateViewModel, entity.TailorOrderItemMeasurementEntity> ();

            //New order with measurement create model 
            CreateMap<model.TailorOrderCreateViewModel, entity.TailorOrderEntity>();
            CreateMap<model.TailorOrderMeasurementCreateViewModel, entity.TailorOrderMeasurementEntity>();

            CreateMap<entity.TailorOrderMeasurementEntity, model.TailorOrderMeasurementUpdateViewModel>();
            CreateMap<model.TailorOrderMeasurementUpdateViewModel, entity.TailorOrderMeasurementEntity>();
            //CreateMap<TSource, TDestination>()

            //TailorOrderMeasurementUpdateViewModel
            //CreateMap<IEnumerable<model.TailorOrderItemCreateViewModel>, IEnumerable<entity.TailorOrderItemEntity>>();
            //CreateMap<IEnumerable<model.TailorOrderItemMeasurementCreateViewModel>, IEnumerable<entity.TailorOrderItemMeasurementEntity>>();


            //TailorOrderStatusTypeViewModel
            CreateMap<model.TailorOrderStatusTypeViewModel, entity.TailorOrderStatusTypeEntity>();

            //TailorWorkerViewModel
            CreateMap<model.TailorWorkerViewModel, entity.TailorWorkerEntity>();

            //UserExtraInfoModel
            CreateMap<model.UserExtraInfoViewModel, entity.UserExtraInfoEntity>();

            //CustomerMeasurementViewModel
            CreateMap<model.CustomerMeasurementCreateValueViewModel, entity.CustomerMeasurementEntity>();
            CreateMap<entity.CustomerMeasurementEntity, model.CustomerMeasurementCreateValueViewModel>();


            //CustomerMeasurementUpdateViewModel

            CreateMap<model.CustomerMeasurementUpdateViewModel, entity.CustomerMeasurementEntity>();
            CreateMap<entity.CustomerMeasurementEntity, model.CustomerMeasurementUpdateViewModel>();

            //CustomerMeasurementValueUpdateViewModel

            CreateMap<model.CustomerMeasurementValueUpdateViewModel, entity.CustomerMeasurementEntity>();
            CreateMap<entity.CustomerMeasurementEntity, model.CustomerMeasurementValueUpdateViewModel>();

            //UserDeviceEntity
            CreateMap<model.UserDeviceModel, entity.UserDeviceEntity>();
            CreateMap<entity.UserDeviceEntity, model.UserDeviceModel>();

        }
    }
}
