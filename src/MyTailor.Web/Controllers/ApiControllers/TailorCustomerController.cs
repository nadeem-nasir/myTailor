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
using Microsoft.AspNetCore.JsonPatch;
using MyTailor.Web.Extensions;
namespace MyTailor.Web.Controllers.ApiControllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TailorCustomerController : BaseApiController
    {
        private readonly IMapper _mapper;
        private readonly ILogger<TailorCustomerController> _logger;
        private readonly ICustomerRepository _customerRepository;
        private readonly ICustomerMeasurementRepository _customerMeasurementRepository;
        public TailorCustomerController(IMapper mapper, ILogger<TailorCustomerController> logger, ICustomerRepository customerRepository,
            ICustomerMeasurementRepository customerMeasurementRepository )
        {
            _mapper = mapper;
            _logger = logger;
            _customerRepository = customerRepository;
            _customerMeasurementRepository = customerMeasurementRepository;
        }

        //Customer info
        //Customer Family info
        //Customer measurement info

        #region Get Methods
        [HttpGet("{id}", Name = "GetCustomer")]
        public async Task<IActionResult> GetById([FromRoute]int id)
        {
            try
            {
                //var t =  await _customerRepository.GetCustomerWithMeasurementAsync(1);
                //_logger.LogInformation("From city controller");
                var retResult = await this._customerRepository.GetByIdAsync(id);
                if (retResult == null)
                {
                    return StatusCode(StatusCodes.Status404NotFound);
                }
                var model = _mapper.Map<viewModel.CustomerViewModel>(retResult);
                return new OkObjectResult(model);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        /// <summary>
        /// search customer with FirstName, LastName , Phone Number 
        /// </summary>
        /// <param name="pageNumber"></param>
        /// <param name="rowsPerPage"></param>
        /// <param name="searchCondition"></param>
        /// <returns></returns>
        [HttpGet("{pageNumber}/{rowsPerPage}/{searchCondition?}", Name = "GetCustomerPageListAsync")]
        public async Task<IActionResult> GetPageListAsync([FromRoute] int pageNumber, int rowsPerPage, string searchCondition = null)
        {
            //will get customer for specific tailor 
            var tailorIdentityUserId = HttpContext.User.GetUserTailorId();
            var retResult = await this._customerRepository.GetPageListAsync(pageNumber, rowsPerPage, tailorIdentityUserId, searchCondition);
            var model = _mapper.Map<IEnumerable<viewModel.CustomerViewModel>>(retResult);
            if (model != null && model.Count() > 0)
            {
                var pagedResult = new viewModel.PagedResult<viewModel.CustomerViewModel>(model, pageNumber, rowsPerPage, (retResult.FirstOrDefault().TotalRows));
                return new OkObjectResult(pagedResult);
            }
            return StatusCode(StatusCodes.Status204NoContent);
        }
        #endregion

        #region Post methods
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] viewModel.CustomerViewModel model)
        {
            try
            {
                if (model == null)
                {
                    return StatusCode(StatusCodes.Status400BadRequest, "model state is null");
                }
                //Set the tailor id for this customer 
                model.TailorIdentityUserId = HttpContext.User.GetUserTailorId();
                var entityToInsert = _mapper.Map<entity.CustomerEntity>(model);
                entityToInsert.CreatedDateTime = System.DateTime.UtcNow;
                var result = await this._customerRepository.InsertAsync(entityToInsert, model.TailorIdentityUserId);
                if (result.HasValue && result.Value > 0)
                {
                    model.CustomerId = result.Value;
                    return CreatedAtRoute("GetCustomer", new { id = model.CustomerId }, model);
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
        public async Task<IActionResult> Put([FromBody] viewModel.CustomerViewModel model)
        {
            try
            {
                if (model == null)
                {
                    return StatusCode(StatusCodes.Status400BadRequest);
                }
                if (model.CustomerId <= 0)
                {
                    return StatusCode(StatusCodes.Status400BadRequest, "Customer Id required");
                }

                //var customer  = this._customerRepository.GetByIdAsync(model.CustomerId);
                //if (customer== null)
                //{
                //    return StatusCode(StatusCodes.Status404NotFound);
                //}

                //model.TailorIdentityUserId = HttpContext.User.GetUserTailorId();
                var entityToUpdate = _mapper.Map<entity.CustomerEntity>(model);
                entityToUpdate.CreatedDateTime = System.DateTime.UtcNow;
                //entityToUpdate. = HttpContext.User.GetUserTailorId();
                var result = await this._customerRepository.UpdateAsync(entityToUpdate);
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
        [HttpPatch("{id}", Name = "PatchCustomer")]
        public async Task<IActionResult> Patch([FromRoute]int id, [FromBody]JsonPatchDocument<viewModel.CustomerViewModel> patchDocument)
        {
            try
            {
                if (patchDocument == null || id <= 0)
                {
                    return StatusCode(StatusCodes.Status400BadRequest, "Customer info required");
                }
                var infoFromDb = await this._customerRepository.GetByIdAsync(id);
                if (infoFromDb == null)
                {
                    return StatusCode(StatusCodes.Status404NotFound);
                }
                var model = _mapper.Map<viewModel.CustomerViewModel>(infoFromDb);
                patchDocument.ApplyTo(model);
                var entityToUpdate = _mapper.Map<entity.CustomerEntity>(model);
                entityToUpdate.CreatedDateTime = System.DateTime.UtcNow;
                var result = await this._customerRepository.UpdateAsync(entityToUpdate);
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
        #region Delete methods

        [HttpDelete("{id}", Name = "DeleteCustomer")]
        public async Task<IActionResult> Delete([FromRoute]int id)
        {
            try
            {
                if (id <= 0)
                {
                    StatusCode(StatusCodes.Status400BadRequest, "id must be greater then zero");
                }
                var result = await this._customerRepository.DeleteByIdAsync(id);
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
        //https://github.com/KevinDockx/AngularASPNetCoreBusinessApplications
        // https://github.com/chsakell/dotnetcore-entityframework-api/blob/master/Scheduler.API/Controllers/SchedulesController.cs
        //https://github.com/NetCoreApps/LiveDemos
        //http://hamidmosalla.com/2017/03/29/asp-net-core-action-results-explained/
    }
}