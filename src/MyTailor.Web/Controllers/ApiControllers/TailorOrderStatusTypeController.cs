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
    public class TailorOrderStatusTypeController : BaseApiController
    {
        private readonly IMapper _mapper;
        private readonly ITailorOrderStatusTypeRepository _tailorOrderStatusTypeRepository;
        private readonly ILogger<TailorOrderStatusTypeController> _logger;
        public TailorOrderStatusTypeController(IMapper mapper, ITailorOrderStatusTypeRepository tailorOrderStatusTypeRepository,
            ILogger<TailorOrderStatusTypeController> logger)
        {
            _mapper = mapper;
            _tailorOrderStatusTypeRepository = tailorOrderStatusTypeRepository;
            _logger = logger;
        }

        #region Get Methods
        /// <summary>
        ///  GetOrderStatusType
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet("{id}", Name = "GetOrderStatusType")]
        public async Task<IActionResult> GetById([FromRoute]int id)
        {
            try
            {
                var retResult = await this._tailorOrderStatusTypeRepository.GetByIdAsync(id);
                if (retResult == null)
                {
                    return StatusCode(StatusCodes.Status404NotFound);
                }
                var model = _mapper.Map<viewModel.TailorOrderStatusTypeViewModel>(retResult);
                return new OkObjectResult(model);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// return list of order status type 
        /// </summary>
        /// <returns></returns>
        [HttpGet(Name = "GetAllOrderStatusType")]
        public async Task<IActionResult> GetAllOrderStatusType()
        {
            try
            {             
                var retResult = await this._tailorOrderStatusTypeRepository.GetAllAsync();
                if (retResult == null)
                {
                    return StatusCode(StatusCodes.Status404NotFound);
                }
                var model = _mapper.Map<IEnumerable<viewModel.TailorOrderStatusTypeViewModel>>(retResult);
                return new OkObjectResult(model);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
        #endregion
    }
}

