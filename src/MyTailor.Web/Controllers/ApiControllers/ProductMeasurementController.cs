using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using entity = MyTailor.Core.Entities;
using viewModel = MyTailor.Web.ApiModels;
using MyTailor.Core.RepositoryInterfaces;
using MyTailor.Web.Extensions;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.JsonPatch;

namespace MyTailor.Web.Controllers.ApiControllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductMeasurementController : BaseApiController
    {
        private readonly IMapper _mapper;
        private readonly IProductMeasurementRepository _productMeasurementRepository;
        private readonly ILogger<ProductMeasurementController> _logger;
        private readonly ICustomerMeasurementRepository _customerMeasurementRepository;
        private readonly ICustomerRepository _customerRepository;
        private readonly IMeasurementTypeRepository _measurementTypeRepository;

        public ProductMeasurementController(IMapper mapper, IProductMeasurementRepository productMeasurementRepository,
            ILogger<ProductMeasurementController> logger,
            ICustomerMeasurementRepository customerMeasurementRepository,
            ICustomerRepository customerRepository,
            IMeasurementTypeRepository measurementTypeRepository)
        {
            this._mapper = mapper;
            this._productMeasurementRepository = productMeasurementRepository;
            _logger = logger;
            _customerMeasurementRepository = customerMeasurementRepository;
            _customerRepository = customerRepository;
            _measurementTypeRepository = measurementTypeRepository;
        }

        //user
        //profile
        //then tailor 

        #region Get Methods
        [HttpGet("{productId}", Name = "GetProductMeasurement")]
        public async Task<IActionResult> GetById([FromRoute]int productId)
        {
            try
            {
                if (productId <= 0)
                {
                    return StatusCode(StatusCodes.Status400BadRequest, "productId required");
                }
                //_logger.LogInformation("From city controller");
                var retResult = await this._productMeasurementRepository.GetByProductIdAsync(productId);
                var tailorIdentityUserId = HttpContext.User.GetUserTailorId();
                var measurementTypeResult = await this._measurementTypeRepository.GetPageListAsync(1, 2000, tailorIdentityUserId, null);
                var model = _mapper.Map<IEnumerable<viewModel.ProductMeasurementCreateViewModel>>(measurementTypeResult);
                if (model != null && model.Count() > 0)
                {
                    foreach (var item in model)
                    {
                        if (retResult != null)
                        {
                            item.IsSelected = retResult.Any(x => x.MeasurementTypeId == item.MeasurementTypeId);
                        }
                        item.ProductId = productId;
                    }
                    var pagedResult = new viewModel.PagedResult<viewModel.ProductMeasurementCreateViewModel>(model, 0, 0, 0);
                    return new OkObjectResult(pagedResult);
                }
                return StatusCode(StatusCodes.Status204NoContent);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// Get the measurement type for a product. also set the customer measurement value 
        /// </summary>
        /// <param name="customerId"></param>
        /// <param name="productId"></param>
        /// <returns></returns>
        [HttpGet("{customerId}/{productId}", Name = "GetCustomerWithProductMeasurement")]
        public async Task<IActionResult> GetCustomerWithProductMeasurement([FromRoute]int customerId, int productId)
        {
            try
            {
                var productMeasurement = await this._productMeasurementRepository.GetProductMeasurementAsync(productId);
                var customerMeasurement = await this._customerRepository.GetCustomerMeasurementAsync(customerId);
                if (customerMeasurement != null && customerMeasurement.Count() > 0)
                {
                    productMeasurement = SetProductMeasurementValues(productMeasurement, customerMeasurement.ToList());
                }
                if (productMeasurement == null)
                {
                    return StatusCode(StatusCodes.Status404NotFound);
                }
                return Ok(productMeasurement);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        //[FromRoute]int productId
        //("{productId}")

        //[HttpGet("{pageNumber}/{rowsPerPage}/{searchCondition?}", Name = "GetProductPageListAsync")]
        //public async Task<IActionResult> GetPageListAsync([FromRoute] int pageNumber, int rowsPerPage, string searchCondition = null)
        //{
        //    var tailorIdentityUserId = HttpContext.User.GetUserTailorId();
        //    var retResult = await this._productMeasurementRepository.GetPageListAsync(pageNumber, rowsPerPage, tailorIdentityUserId, searchCondition);
        //    var model = _mapper.Map<IEnumerable<viewModel.ProductViewModel>>(retResult);
        //    var pagedResult = new viewModel.PagedResult<viewModel.ProductViewModel>(model, pageNumber, rowsPerPage, (retResult.FirstOrDefault().TotalRows));
        //    return new OkObjectResult(pagedResult);
        //}
        #endregion

        #region Post methods
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] List<viewModel.ProductMeasurementCreateViewModel> model)
        {
            try
            {
                if (model == null)
                {
                    return StatusCode(StatusCodes.Status400BadRequest, "model state is null");
                }

                model = model.Where(x => x.IsSelected).ToList(); //Remove unselected 
                var entityToInsert = _mapper.Map<IEnumerable<entity.ProductMeasurementEntity>>(model);
                //var result = await this._productMeasurementRepository.InsertAsync(entityToInsert.ToList());//update 2018-09-28
                var result = await this._productMeasurementRepository.InsertOrUpdateAsync(entityToInsert.ToList());
                if (result.HasValue && result.Value > 0)
                {
                    //model.ProductId = result.Value;
                    return CreatedAtRoute("GetProductMeasurement", new { productId = model.FirstOrDefault().ProductId }, model);
                }
                return StatusCode(StatusCodes.Status400BadRequest);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        #endregion
        #region Put methods
        [HttpPut]
        public async Task<IActionResult> Put([FromBody] List<viewModel.ProductMeasurementViewModel> model)
        {
            try
            {
                if (model == null)
                {
                    return StatusCode(StatusCodes.Status400BadRequest);
                }
                var entityToUpdate = _mapper.Map<entity.ProductMeasurementEntity>(model);
                var result = await this._productMeasurementRepository.UpdateAsync(entityToUpdate);
                if (result)
                {
                    return StatusCode(StatusCodes.Status200OK);
                }
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        #endregion
        #region patch
        //[HttpPatch("{id}", Name = "PatchProduct")]
        //public async Task<IActionResult> Patch([FromRoute]int id, [FromBody]JsonPatchDocument<viewModel.ProductMeasurementViewModel> patchDocument)
        //{
        //    try
        //    {
        //        if (patchDocument == null || id <= 0)
        //        {
        //            return BadRequest();
        //        }
        //        var infoFromDb = await this._productMeasurementRepository.GetByIdAsync(id);
        //        if (infoFromDb == null)
        //        {
        //            return StatusCode(StatusCodes.Status404NotFound);
        //        }
        //        var model = _mapper.Map<viewModel.ProductMeasurementViewModel>(infoFromDb);
        //        patchDocument.ApplyTo(model);
        //        var entityToUpdate = _mapper.Map<entity.ProductMeasurementEntity>(model);
        //        var result = await this._productMeasurementRepository.UpdateAsync(entityToUpdate);
        //        if (result)
        //        {
        //            return StatusCode(StatusCodes.Status200OK);
        //        }
        //        return StatusCode(StatusCodes.Status500InternalServerError);
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
        //    }
        //}

        #endregion
        #region Delete methods

        [HttpDelete("{productId}/{measurementTypeId}", Name = "DeleteProductMeasurement")]
        public async Task<IActionResult> Delete([FromRoute]int productId, int measurementTypeId)
        {
            try
            {
                if (productId <= 0)
                {
                    StatusCode(StatusCodes.Status400BadRequest, "productId must be greater then zero");
                }
                if (measurementTypeId <= 0)
                {
                    StatusCode(StatusCodes.Status400BadRequest, "measurementTypeId must be greater then zero");
                }
                var result = await this._productMeasurementRepository.DeleteByIdAsync(productId, measurementTypeId);
                if (result)
                {
                    return StatusCode(StatusCodes.Status204NoContent);
                }
                return StatusCode(StatusCodes.Status400BadRequest);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
        #endregion

        #region private methods 
        private entity.ProductMeasurementViewModel SetProductMeasurementValues(entity.ProductMeasurementViewModel productMeasurementViewModel, List<entity.CustomerMeasurementEntity> customerMeasurementEntity)
        {
            foreach (var productMeasurement in productMeasurementViewModel.ProductMeasurement)
            {
                var measurement = customerMeasurementEntity.Where(cc => cc.MeasurementTypeId == productMeasurement.MeasurementTypeId).FirstOrDefault();

                if (measurement != null)
                {
                    productMeasurement.MeasurementTypeValue = measurement.MeasurementTypeValue;
                }
            }
            return productMeasurementViewModel;
        }
        #endregion
    }
}