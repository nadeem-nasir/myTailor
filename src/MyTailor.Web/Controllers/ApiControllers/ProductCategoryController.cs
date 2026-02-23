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

namespace MyTailor.Web.Controllers.ApiControllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductCategoryController : BaseApiController
    {
        private readonly IMapper _mapper;
        private readonly ILogger<ProductController> _logger;
        private readonly IProductCategoryRepository _productCategoryRepository;
        ProductCategoryController(IMapper mapper, ILogger<ProductController> logger, IProductCategoryRepository productCategoryRepository)
        {
            _logger = logger;
            _mapper = mapper;
            _productCategoryRepository = productCategoryRepository;
        }

        #region Get Methods
        [HttpGet("{id}", Name = "GetProductCategory")]
        public async Task<IActionResult> GetById([FromRoute]int id)
        {
            try
            {
                //_logger.LogInformation("From city controller");
                var retResult = await this._productCategoryRepository.GetByIdAsync(id);
                if (retResult == null)
                {
                    return StatusCode(StatusCodes.Status404NotFound);
                }
                var model = _mapper.Map<viewModel.ProductCategoryViewModel>(retResult);
                return Ok(model);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        //[HttpGet("{pageNumber}/{rowsPerPage}/{searchCondition?}", Name = "GetProductPageListAsync")]
        //public async Task<IActionResult> GetPageListAsync([FromRoute] int pageNumber, int rowsPerPage, string searchCondition = null)
        //{
        //    var retResult = await this._productCategoryRepository.GetPageListAsync(pageNumber, rowsPerPage, searchCondition);
        //    var model = _mapper.Map<IEnumerable<viewModel.ProductCategoryViewModel>>(retResult);
        //    var pagedResult = new viewModel.PagedResult<viewModel.ProductCategoryViewModel>(model, pageNumber, rowsPerPage, (retResult.FirstOrDefault().TotalRows));
        //    return new OkObjectResult(pagedResult);
        //}
        #endregion

        #region Post methods
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] viewModel.ProductCategoryViewModel model)
        {
            try
            {
                if (model == null)
                {
                    return StatusCode(StatusCodes.Status400BadRequest, "model state is null");
                }
                var entityToInsert = _mapper.Map<entity.ProductCategoryEntity>(model);
                var result = await this._productCategoryRepository.InsertAsync(entityToInsert);
                if (result.HasValue && result.Value > 0)
                {
                    model.ProductCategoryId = result.Value;
                    return CreatedAtRoute("ProductCategory", new { id = model.ProductCategoryId }, model);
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
        public async Task<IActionResult> Put([FromBody] viewModel.ProductCategoryViewModel model)
        {
            try
            {
                if (model == null)
                {
                    return StatusCode(StatusCodes.Status400BadRequest);
                }
                var entityToUpdate = _mapper.Map<entity.ProductCategoryEntity>(model);
                var result = await this._productCategoryRepository.UpdateAsync(entityToUpdate);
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
        [HttpPatch("{id}", Name = "PatchProductCategory")]
        public async Task<IActionResult> Patch([FromRoute]int id, [FromBody]JsonPatchDocument<viewModel.ProductCategoryViewModel> patchDocument)
        {
            try
            {
                if (patchDocument == null || id <= 0)
                {
                    return BadRequest();
                }
                var infoFromDb = await this._productCategoryRepository.GetByIdAsync(id);
                if (infoFromDb == null)
                {
                    return StatusCode(StatusCodes.Status404NotFound);
                }
                var model = _mapper.Map<viewModel.ProductCategoryViewModel>(infoFromDb);
                patchDocument.ApplyTo(model);
                var entityToUpdate = _mapper.Map<entity.ProductCategoryEntity>(model);
                var result = await this._productCategoryRepository.UpdateAsync(entityToUpdate);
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

        [HttpDelete("{id}", Name = "DeleteProductCategory")]
        public async Task<IActionResult> Delete([FromRoute]int id)
        {
            try
            {
                if (id <= 0)
                {
                    StatusCode(StatusCodes.Status400BadRequest, "id must be greater then zero");
                }
                var result = await this._productCategoryRepository.DeleteByIdAsync(id);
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