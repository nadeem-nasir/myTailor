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
    [Authorize]
    public class CityController : BaseApiController
    {
        private readonly IMapper _mapper;
        private readonly ICityRepository _cityRepository;
        private readonly ILogger<CityController> _logger;
        public CityController(IMapper mapper, ICityRepository cityRepository, ILogger<CityController> logger)
        {
            this._mapper = mapper;
            this._cityRepository = cityRepository;
            _logger = logger;
        }
        #region Get Methods
        /// <summary>
        /// Get city by id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet("{id}", Name = "GetCity")]
        public async Task<IActionResult> GetById([FromRoute]int id)
        {
            try
            {
                //_logger.LogInformation("From city controller");
                var retResult = await this._cityRepository.GetByIdAsync(id);
                if (retResult == null)
                {
                    return StatusCode(StatusCodes.Status404NotFound);
                }
                var model = _mapper.Map<viewModel.CityViewModel>(retResult);
                return new OkObjectResult(model);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// get and search city wit page
        /// </summary>
        /// <param name="pageNumber"></param>
        /// <param name="rowsPerPage"></param>
        /// <param name="searchCondition"></param>
        /// <returns></returns>
        [HttpGet("{pageNumber}/{rowsPerPage}/{searchCondition?}", Name = "GetCityPageListAsync")]
        public async Task<IActionResult> GetPageListAsync([FromRoute] int pageNumber, int rowsPerPage, string searchCondition = null)
        {
            var countryId = HttpContext.User.GetUserCountryId();
            var retResult = await this._cityRepository.GetPageListAsync(pageNumber, rowsPerPage, countryId, searchCondition);
            var model = _mapper.Map<IEnumerable<viewModel.CityViewModel>>(retResult);
            if (model != null && model.Count() > 0)
            {

                var pagedResult = new viewModel.PagedResult<viewModel.CityViewModel>(model, pageNumber, rowsPerPage, (retResult.FirstOrDefault().TotalRows));


                return new OkObjectResult(pagedResult);
            }
            return StatusCode(StatusCodes.Status204NoContent);
        }
        #endregion

        #region Post methods
        /// <summary>
        /// Create new city 
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] viewModel.CityViewModel model)
        {
            try
            {
                if (model == null)
                {
                    return StatusCode(StatusCodes.Status400BadRequest, "model state is null");
                }
                var countryId = HttpContext.User.GetUserCountryId();
                if (model.CountryId<= 0)
                {
                    model.CountryId = countryId;
                }
                var entityToInsert = _mapper.Map<entity.CityEntity>(model);
                var result = await this._cityRepository.InsertAsync(entityToInsert);
                if (result.HasValue && result.Value > 0)
                {
                    model.CityId = result.Value;
                    return CreatedAtRoute("GetCity", new { id = model.CityId }, model);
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
        public async Task<IActionResult> Put([FromBody] viewModel.CityViewModel model)
        {
            try
            {
                if (model == null)
                {
                    return StatusCode(StatusCodes.Status400BadRequest);
                }
                var entityToUpdate = _mapper.Map<entity.CityEntity>(model);
                var result = await this._cityRepository.UpdateAsync(entityToUpdate);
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
        /// <summary>
        /// partial update city 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="patchDocument"></param>
        /// <returns></returns>
        [HttpPatch("{id}", Name = "PatchCity")]
        public async Task<IActionResult> PatchCity([FromRoute]int id, [FromBody]JsonPatchDocument<viewModel.CityViewModel> patchDocument)
        {
            try
            {
                if (patchDocument == null || id <= 0)
                {
                    return BadRequest();
                }
                var infoFromDb = await this._cityRepository.GetByIdAsync(id);
                if (infoFromDb == null)
                {
                    return StatusCode(StatusCodes.Status404NotFound);
                }
                var model = _mapper.Map<viewModel.CityViewModel>(infoFromDb);
                patchDocument.ApplyTo(model);
                var entityToUpdate = _mapper.Map<entity.CityEntity>(model);
                var result = await this._cityRepository.UpdateAsync(entityToUpdate);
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
        /// <summary>
        /// Delete city 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpDelete("{id}", Name = "DeleteCity")]
        public async Task<IActionResult> Delete([FromRoute]int id)
        {
            try
            {
                if (id <= 0)
                {
                    StatusCode(StatusCodes.Status400BadRequest, "id must be greater then zero");
                }
                var result = await this._cityRepository.DeleteByIdAsync(id);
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
