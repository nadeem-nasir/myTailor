using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using entity = MyTailor.Core.Entities;
using viewModel = MyTailor.Web.ApiModels;
using MyTailor.Core.RepositoryInterfaces;
using AutoMapper;
using Microsoft.Extensions.Logging;
using MyTailor.Web.Extensions;
using MyTailor.Core.CommonEnums;

namespace MyTailor.Web.Controllers.ApiControllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TailorCustomerMeasurementController : BaseApiController
    {
        private readonly IMapper _mapper;
        private readonly ILogger<TailorCustomerMeasurementController> _logger;      
        private readonly ICustomerMeasurementRepository _customerMeasurementRepository;
        //private readonly ITailorOrderMeasurementRepository _tailorOrderMeasurementRepository;
        //private readonly ITailorOrderRepository _tailorOrderRepository;
        public TailorCustomerMeasurementController(IMapper mapper, ILogger<TailorCustomerMeasurementController> logger,
            ICustomerMeasurementRepository customerMeasurementRepository)
        {
            _mapper = mapper;
            _logger = logger;
            _customerMeasurementRepository = customerMeasurementRepository;
        }

        #region Get Methods
        /// <summary>
        /// Get city by id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        //[HttpGet("{id}", Name = "GetCustomerMeasurement")]
        //public async Task<IActionResult> GetById([FromRoute]int id)
        //{
        //    try
        //    {
        //        //_logger.LogInformation("From city controller");
        //        var retResult = await this._customerMeasurementRepository.GetByIdAsync(id);
        //        if (retResult == null)
        //        {
        //            return StatusCode(StatusCodes.Status404NotFound);
        //        }
        //        var model = _mapper.Map<viewModel.CustomerMeasurementCreateViewModel>(retResult);
        //        return new OkObjectResult(model);
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
        //    }
        //}
        #endregion
        #region Post methods
        /// <summary>
        /// Create new city 
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] viewModel.CustomerMeasurementCreateViewModel model)
        {
            try
            {
                if (model == null)
                {
                    return StatusCode(StatusCodes.Status400BadRequest, "model state is null");
                }
                if(model.CustomerId<= 0)
                {
                    return StatusCode(StatusCodes.Status400BadRequest, "Customer id required");
                }
                var entityToInsert = _mapper.Map<IEnumerable<entity.CustomerMeasurementEntity>>(model.CustomerMeasurements);
                var result = await this._customerMeasurementRepository.InsertAsync(model.CustomerId , entityToInsert);
                if (result.HasValue && result.Value > 0)
                {
                    model.CustomerMeasurementId = result.Value;
                    return CreatedAtRoute("GetCustomerMeasurement", new { id = model.CustomerMeasurementId }, model);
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
        /// <summary>
        /// full update city
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPut]
        public async Task<IActionResult> Put([FromBody] viewModel.CustomerMeasurementUpdateViewModel model)
        {
            try
            {
                if (model == null)
                {
                    return StatusCode(StatusCodes.Status400BadRequest);
                }
                if (model.CustomerId <= 0)
                {
                    return StatusCode(StatusCodes.Status400BadRequest, "Customer id required");
                }
                var entityToUpdate = _mapper.Map<IEnumerable<entity.CustomerMeasurementEntity>>(model.CustomerMeasurements);
                var result = await this._customerMeasurementRepository.UpdateAsync(model.CustomerId, entityToUpdate);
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
        #endregion
        #region Delete methods
        /// <summary>
        /// Delete city 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        //[HttpDelete("{id}", Name = "DeleteCustomerMeasurement")]
        //public async Task<IActionResult> Delete([FromRoute]int id)
        //{
        //    try
        //    {
        //        if (id <= 0)
        //        {
        //            StatusCode(StatusCodes.Status400BadRequest, "id must be greater then zero");
        //        }
        //        var result = await this._customerMeasurementRepository.DeleteByIdAsync(id);
        //        if (result)
        //        {
        //            return StatusCode(StatusCodes.Status204NoContent);
        //        }
        //        return StatusCode(StatusCodes.Status400BadRequest);
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
        //    }
        //}
        #endregion
    }
}