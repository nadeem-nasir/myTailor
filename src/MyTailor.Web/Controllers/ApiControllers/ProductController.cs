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
using MyTailor.Core.CommonEnums;

namespace MyTailor.Web.Controllers.ApiControllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : BaseApiController
    {
        private readonly IMapper _mapper;
        private readonly ILogger<ProductController> _logger;
        private readonly IProductRepository _productRepository;
        public ProductController(IMapper mapper, ILogger<ProductController> logger, IProductRepository productRepository)
        {
            _logger = logger;
            _mapper = mapper;
            _productRepository = productRepository;
        }

        #region Get Methods
        [HttpGet("{id}", Name = "GetProduct")]
        public async Task<IActionResult> GetById([FromRoute]int id)
        {
            try
            {
                //_logger.LogInformation("From city controller");
                var retResult = await this._productRepository.GetByIdAsync(id);
                if (retResult == null)
                {
                    return StatusCode(StatusCodes.Status404NotFound);
                }
                var model = _mapper.Map<viewModel.ProductViewModel>(retResult);
                return Ok(model);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        [HttpGet("{pageNumber}/{rowsPerPage}/{searchCondition?}", Name = "GetProductPageListAsync")]
        public async Task<IActionResult> GetPageListAsync([FromRoute] int pageNumber, int rowsPerPage, string searchCondition = null)
        {
            var tailorIdentityUserId = HttpContext.User.GetUserTailorId();
            var countryId = HttpContext.User.GetUserCountryId();
            var retResult = await this._productRepository.GetPageListAsync(pageNumber, rowsPerPage, tailorIdentityUserId, searchCondition, countryId);
            var model = _mapper.Map<IEnumerable<viewModel.ProductViewModel>>(retResult);
            if (model != null && model.Count() > 0)
            {
                var pagedResult = new viewModel.PagedResult<viewModel.ProductViewModel>(model, pageNumber, rowsPerPage, (retResult.FirstOrDefault().TotalRows));
                return new OkObjectResult(pagedResult);
            }
            return StatusCode(StatusCodes.Status204NoContent);
        }
        #endregion

        #region Post methods
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] viewModel.ProductViewModel model)
        {
            try
            {
                if (model == null)
                {
                    return StatusCode(StatusCodes.Status400BadRequest, "model state is null");
                }
                var entityToInsert = _mapper.Map<entity.ProductEntity>(model);
                entityToInsert.ProductType = (int)ProductType.DefaultProduct;
                entityToInsert.TailorIdentityUserId = HttpContext.User.GetUserTailorId();
                var countryId = HttpContext.User.GetUserCountryId();
                entityToInsert.CountryId = countryId;
                var result = await this._productRepository.InsertAsync(entityToInsert);
                if (result.HasValue && result.Value > 0)
                {
                    model.ProductId = result.Value;
                    return CreatedAtRoute("GetProduct", new { id = model.ProductId }, model);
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
        public async Task<IActionResult> Put([FromBody] viewModel.ProductViewModel model)
        {
            try
            {
                if (model == null)
                {
                    return StatusCode(StatusCodes.Status400BadRequest);
                }
                model.TailorIdentityUserId = HttpContext.User.GetUserTailorId();
                //if(!model.TailorIdentityUserId.HasValue || model.TailorIdentityUserId.Value<= 0)
                //{
                //    model.TailorIdentityUserId 
                //}
                var entityToUpdate = _mapper.Map<entity.ProductEntity>(model);
                var result = await this._productRepository.UpdateAsync(entityToUpdate);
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
        [HttpPatch("{id}", Name = "PatchProduct")]
        public async Task<IActionResult> Patch([FromRoute]int id, [FromBody]JsonPatchDocument<viewModel.ProductViewModel> patchDocument)
        {
            try
            {
                if (patchDocument == null || id <= 0)
                {
                    return BadRequest();
                }
                var infoFromDb = await this._productRepository.GetByIdAsync(id);
                if (infoFromDb == null)
                {
                    return StatusCode(StatusCodes.Status404NotFound);
                }
                var model = _mapper.Map<viewModel.ProductViewModel>(infoFromDb);
                patchDocument.ApplyTo(model);
                var entityToUpdate = _mapper.Map<entity.ProductEntity>(model);
                var result = await this._productRepository.UpdateAsync(entityToUpdate);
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

        [HttpDelete("{id}", Name = "DeleteProduct")]
        public async Task<IActionResult> Delete([FromRoute]int id)
        {
            try
            {
                if (id <= 0)
                {
                    StatusCode(StatusCodes.Status400BadRequest, "id must be greater then zero");
                }
                var countryId = HttpContext.User.GetUserCountryId();

                var result = await this._productRepository.DeleteByIdAsync(id, countryId);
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
    //MeasurementType
    //Product
    //Product Category
    //Product measurement 
}