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
using Microsoft.AspNetCore.Identity;
using MyTailor.Web.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.JsonPatch;
using MyTailor.Web.Extensions;
using MyTailor.Core.CommonEnums;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace MyTailor.Web.Controllers.ApiControllers
{
    [Route("api/[controller]")]
    public class TailorOrderItemController : BaseApiController
    {
        //ToDo: later 
        /*
        private readonly IMapper _mapper;
        private readonly ILogger<TailorOrderItemController> _logger;
        private readonly ITailorOrderItemRepository _tailorOrderItemRepository;
        public TailorOrderItemController(IMapper mapper, ILogger<TailorOrderItemController> logger,
            ITailorOrderItemRepository tailorOrderItemRepository)
        {
            _mapper = mapper;
            _logger = logger;
            _tailorOrderItemRepository = tailorOrderItemRepository;
        }
            
        //search order by order id
        //search order by customer name, phone number, last name 
        //search order by customer id 
        //var countryId = HttpContext.User.GetUserCountryId();
        //if (model.CountryId <= 0)
        //{
        //    model.CountryId = countryId;
        //}
        #region Get Methods

        [HttpGet("{id}", Name = "GetOrderItem")]
        public async Task<IActionResult> GetById([FromRoute]int id)
        {
            try
            {
                //_logger.LogInformation("From city controller");
                var retResult = await this._tailorOrderItemRepository.GetByIdAsync(id);
                if (retResult == null)
                {
                    return StatusCode(StatusCodes.Status404NotFound);
                }
                var model = _mapper.Map<viewModel.TailorOrderItemViewModel>(retResult);
                return new OkObjectResult(model);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
       
        #endregion


        #region Post methods
        [HttpPost("{orderId?}", Name = "CreateOrderItem")]
        public async Task<IActionResult> Create([FromRoute] int orderId, [FromBody] viewModel.TailorOrderItemCreateOrUpdateViewModel model)
        {
            try
            {
                if (model == null)
                {
                    return StatusCode(StatusCodes.Status400BadRequest, "model state is null");
                }
                var tailorId = HttpContext.User.GetUserTailorId();
                if (model.OrderId <= 0 && orderId > 0)
                {
                    model.OrderId = orderId;
                }
                else if (model.OrderId <= 0)
                {
                    return StatusCode(StatusCodes.Status400BadRequest, "customerId is required");
                }               
                if(model.TailorIdentityUserId<= 0)
                {
                    model.TailorIdentityUserId = HttpContext.User.GetUserTailorId();
                }               
                //mapper 
                var entityToInsert = _mapper.Map<entity.TailorOrderItemEntity>(model);           
                var result = await this._tailorOrderItemRepository.InsertAsync(entityToInsert);
                if (result.HasValue && result.Value > 0)
                {
                    //model.or = result.Value;
                    return CreatedAtRoute("GetOrderItem", new { id = result.Value }, model);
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
        public async Task<IActionResult> Put([FromBody] viewModel.TailorOrderItemCreateOrUpdateViewModel model)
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
                var entityToUpdate = _mapper.Map<entity.TailorOrderItemEntity>(model);               
                var result = await this._tailorOrderItemRepository.UpdateAsync(entityToUpdate);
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

        [HttpDelete("{id}", Name = "DeleteOrderItem")]
        public async Task<IActionResult> Delete([FromRoute]int id)
        {
            try
            {
                if (id <= 0)
                {
                    StatusCode(StatusCodes.Status400BadRequest, "id must be greater then zero");
                }
                var result = await this._tailorOrderItemRepository.DeleteByIdAsync(id);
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
        */
    }

}



//get order item 
//update order item 
//delete order item 
//patch order item 
//view detail or order items
//update order items wit its measurement 
//search order items



//// GET: api/<controller>
//[HttpGet]
//public IEnumerable<string> Get()
//{
//    return new string[] { "value1", "value2" };
//}

//// GET api/<controller>/5
//[HttpGet("{id}")]
//public string Get(int id)
//{
//    return "value";
//}

//// POST api/<controller>
//[HttpPost]
//public void Post([FromBody]string value)
//{
//}

//// PUT api/<controller>/5
//[HttpPut("{id}")]
//public void Put(int id, [FromBody]string value)
//{
//}

//// DELETE api/<controller>/5
//[HttpDelete("{id}")]
//public void Delete(int id)
//{
//}