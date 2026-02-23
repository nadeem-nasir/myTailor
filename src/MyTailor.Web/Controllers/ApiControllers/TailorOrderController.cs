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
    public class TailorOrderController : BaseApiController
    {
        private readonly IMapper _mapper;
        private readonly ILogger<TailorOrderController> _logger;
        private readonly ITailorOrderRepository _tailorOrderRepository;
        private readonly ICustomerMeasurementRepository _customerMeasurementRepository;
        private readonly ITailorOrderMeasurementRepository _tailorOrderMeasurementRepository;
        private readonly ICustomerRepository _customerRepository;
        public TailorOrderController(IMapper mapper, ILogger<TailorOrderController> logger,
            ITailorOrderRepository tailorOrderRepository,
            ICustomerMeasurementRepository customerMeasurementRepository,
             ITailorOrderMeasurementRepository tailorOrderMeasurementRepository,
             ICustomerRepository customerRepository)
        {
            _mapper = mapper;
            _logger = logger;
            _tailorOrderRepository = tailorOrderRepository;
            _customerMeasurementRepository = customerMeasurementRepository;
            _tailorOrderMeasurementRepository = tailorOrderMeasurementRepository;
            _customerRepository = customerRepository;
        }

        #region Get Methods
        [HttpGet("{id}", Name = "GetOrder")]
        public async Task<IActionResult> GetById([FromRoute]int id)
        {
            try
            {
                //_logger.LogInformation("From city controller");
                var retResult = await this._tailorOrderRepository.GetByIdAsync(id);
                if (retResult == null)
                {
                    return StatusCode(StatusCodes.Status404NotFound);
                }
                var model = _mapper.Map<viewModel.TailorOrderViewModel>(retResult);
                return new OkObjectResult(model);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
        
        [HttpGet("OrderStatus/{orderStatusId}/{pageNumber}/{rowsPerPage}/{searchCondition?}", Name = "GetByOrderStatusId")]
        public async Task<IActionResult> GetByOrderStatusId([FromRoute]int orderStatusId, int pageNumber, int rowsPerPage, string searchCondition = null)
        {
            try
            {               
                var tailorIdentityUserId = HttpContext.User.GetUserTailorId();
                var retResult = await this._tailorOrderRepository.GetByOrderStatusId(tailorIdentityUserId, orderStatusId, pageNumber, rowsPerPage, searchCondition);
                if (retResult == null)
                {
                    return StatusCode(StatusCodes.Status404NotFound);
                }
                var model = _mapper.Map< IEnumerable<viewModel.TailorOrderViewModel>>(retResult);
                if (model.Count() > 0)
                {
                    var pagedResult = new viewModel.PagedResult<viewModel.TailorOrderViewModel>(model, pageNumber, rowsPerPage, (retResult.FirstOrDefault().TotalRows));
                    return new OkObjectResult(pagedResult);
                }
                else
                {
                    return StatusCode(StatusCodes.Status204NoContent);
                }
                //return new OkObjectResult(model);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        [HttpGet("{pageNumber}/{rowsPerPage}/{searchCondition?}", Name = "GetTailorOrderPageListAsync")]
        public async Task<IActionResult> GetPageListAsync([FromRoute] int pageNumber, int rowsPerPage, string searchCondition = null)
        {
            var countryId = HttpContext.User.GetUserCountryId();
            var tailorIdentityUserId = HttpContext.User.GetUserTailorId();
            var retResult = await this._tailorOrderRepository.GetDetailPageListAsync(pageNumber, rowsPerPage, tailorIdentityUserId, searchCondition);
            var model = _mapper.Map<IEnumerable<viewModel.TailorOrderViewModel>>(retResult);
            if (model.Count() > 0)
            {
                var pagedResult = new viewModel.PagedResult<viewModel.TailorOrderViewModel>(model, pageNumber, rowsPerPage, (retResult.FirstOrDefault().TotalRows));
                return new OkObjectResult(pagedResult);
            }
            else
            {
                return StatusCode(StatusCodes.Status204NoContent);
            }
        }
        #endregion

        #region Post methods
        [HttpPost("{customerId?}", Name = "CreateOrder")]
        public async Task<IActionResult> Create([FromRoute] int customerId, [FromBody] viewModel.TailorOrderCreateViewModel model)
        {
            try
            {
                if (model == null)
                {
                    return StatusCode(StatusCodes.Status400BadRequest, "model state is null");
                }
                var tailorId = HttpContext.User.GetUserTailorId();
                if (model.CustomerId <= 0 && customerId > 0)
                {
                    model.CustomerId = customerId;
                }
                else if (model.CustomerId <= 0)
                {
                    return StatusCode(StatusCodes.Status400BadRequest, "customerId is required");
                }
                if (model.ProductMeasurement.Count() <= 0)
                {
                    return StatusCode(StatusCodes.Status400BadRequest, "Order measurement is required");
                }
                //mapper 
                var entityToInsert = _mapper.Map<entity.TailorOrderEntity>(model);
                //not in mapper , set manually 
                entityToInsert.TailorIdentityUserId = tailorId;
                entityToInsert.CreatedDateTime = DateTime.UtcNow;
                entityToInsert.OrderStatus = (int)TailorOrderStatusType.Received;
                var result = await this._tailorOrderRepository.InsertAsync(entityToInsert);
                if (result.HasValue && result.Value > 0)
                {
                    var customerMeasurement = await _customerMeasurementRepository.InsertOrUpdateAsync(customerId, entityToInsert.ProductMeasurement);
                    await _customerRepository.UpdateCreatedDateTimeAsync(model.CustomerId, System.DateTime.UtcNow);
                    //model.or = result.Value;
                    return CreatedAtRoute("GetOrder", new { id = result.Value }, model);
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

        //full update 
        [HttpPut]
        public async Task<IActionResult> Put([FromBody] viewModel.TailorOrderCreateViewModel model)
        {
            try
            {
                if (model == null)
                {
                    return StatusCode(StatusCodes.Status400BadRequest);
                }

                var tailorId = HttpContext.User.GetUserTailorId();

                if (model.TailorIdentityUserId <= 0)
                {
                    model.TailorIdentityUserId = tailorId;
                }
                var entityToUpdate = _mapper.Map<entity.TailorOrderEntity>(model);

                if (entityToUpdate.OrderStatus <= 0)
                {
                    entityToUpdate.OrderStatus = (int)TailorOrderStatusType.Received;
                }
                var result = await this._tailorOrderRepository.UpdateAsync(entityToUpdate);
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

        //end full update 

        //Order measurement update 
        [HttpPut("OrderMeasurement/{orderId}", Name = "UpdateOrderMeasurement")]
        public async Task<IActionResult> PutOrderMeasurement([FromRoute]int orderId, [FromBody] IEnumerable<viewModel.TailorOrderMeasurementUpdateViewModel> model)
        {
            try
            {
                if (model == null)
                {
                    return StatusCode(StatusCodes.Status400BadRequest);
                }
                if (orderId <= 0)
                {
                    return StatusCode(StatusCodes.Status400BadRequest, "orderId required");
                }
                if (model.Count() <= 0)
                {
                    return StatusCode(StatusCodes.Status400BadRequest, "orderId measurement required");
                }
                var entityToUpdate = _mapper.Map<IEnumerable<entity.TailorOrderMeasurementEntity>>(model);
                var result = await _tailorOrderMeasurementRepository.UpdateAsync(orderId, entityToUpdate);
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
        //end order measurement update 
        //Order status update 
        [HttpPut("OrderStatus/{orderId}/{orderStatusId}", Name = "UpdateOrderStatus")]
        public async Task<IActionResult> PutOrderStatus([FromRoute]int orderId, int orderStatusId)
        {
            try
            {
                if (orderId <= 0 || orderStatusId <= 0)
                {
                    return StatusCode(StatusCodes.Status400BadRequest, "orderId and orderStatusId required");
                }
                var infoFromDb = await this._tailorOrderRepository.GetByIdAsync(orderId);
                if (infoFromDb == null)
                {
                    return StatusCode(StatusCodes.Status404NotFound);
                }
                infoFromDb.OrderStatus = orderStatusId;
                var result = await this._tailorOrderRepository.UpdatePartialAsync(infoFromDb);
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
        [HttpDelete("{id}", Name = "DeleteOrder")]
        public async Task<IActionResult> Delete([FromRoute]int id)
        {
            try
            {
                if (id <= 0)
                {
                    StatusCode(StatusCodes.Status400BadRequest, "id must be greater then zero");
                }
                var result = await this._tailorOrderRepository.DeleteByIdAsync(id);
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
    }
}

//Performance tips and tricks 
//http://www.michalbialecki.com/2018/04/19/how-to-send-many-requests-in-parallel-in-asp-net-core/


//search order by order id
//search order by customer name, phone number, last name 
//search order by customer id 
//update
//view 
//var countryId = HttpContext.User.GetUserCountryId();
//if (model.CountryId <= 0)
//{
//    model.CountryId = countryId;
//}

//TailorOrder
//TailorOrderItemEntity
//TailorOrderItemMeasurementEntity
//TailorOrderItemPictureEntity
//TailorOrderStatusTypeEntity
//var model = _mapper.Map<viewModel.CustomerViewModel>(infoFromDb);
//patchDocument.ApplyTo(model);
//var entityToUpdate = _mapper.Map<entity.CustomerEntity>(model);