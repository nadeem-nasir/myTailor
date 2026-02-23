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
    public class MeasurementTypeController : BaseApiController
    {
        private readonly IMapper _mapper;
        private readonly ILogger<MeasurementTypeController> _logger;
        private readonly IMeasurementTypeRepository _measurementTypeRepository;
        public MeasurementTypeController(IMapper mapper, ILogger<MeasurementTypeController> logger, IMeasurementTypeRepository measurementTypeRepository)
        {
            _mapper = mapper;
            _logger = logger;
            _measurementTypeRepository= measurementTypeRepository;
        }

        #region Get Methods
        [HttpGet("{id}", Name = "GetMeasurementType")]
        public async Task<IActionResult> GetById([FromRoute]int id)
        {
            try
            {
                //_logger.LogInformation("From city controller");
                var retResult = await this._measurementTypeRepository.GetByIdAsync(id);
                if (retResult == null)
                {
                    return StatusCode(StatusCodes.Status404NotFound);
                }
                var model = _mapper.Map<viewModel.MeasurementTypeViewModel>(retResult);
                return Ok(model);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [HttpGet(Name = "GetAllMeasurementType")]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var tailorIdentityUserId = HttpContext.User.GetUserTailorId();
                var retResult = await this._measurementTypeRepository.GetPageListAsync(1, 200, tailorIdentityUserId, null);
                var model = _mapper.Map<IEnumerable<viewModel.MeasurementTypeViewModel>>(retResult);
                if (model != null && model.Count() > 0)
                {
                    var pagedResult = new viewModel.PagedResult<viewModel.MeasurementTypeViewModel>(model, 0, 0, 0);
                    return new OkObjectResult(pagedResult);
                }
                return StatusCode(StatusCodes.Status204NoContent);                
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [HttpGet("{pageNumber}/{rowsPerPage}/{searchCondition?}", Name = "GetMeasurementTypePageListAsync")]
        public async Task<IActionResult> GetPageListAsync([FromRoute] int pageNumber, int rowsPerPage, string searchCondition = null)
        {           
            //get default and tailor specific measurement type 
            var tailorIdentityUserId = HttpContext.User.GetUserTailorId();
            var retResult = await this._measurementTypeRepository.GetPageListAsync(pageNumber, rowsPerPage, tailorIdentityUserId , searchCondition);
            var model = _mapper.Map<IEnumerable<viewModel.MeasurementTypeViewModel>>(retResult);
            if (model != null && model.Count() > 0)
            {
                var pagedResult = new viewModel.PagedResult<viewModel.MeasurementTypeViewModel>(model, pageNumber, rowsPerPage, (retResult.FirstOrDefault().TotalRows));
                return new OkObjectResult(pagedResult);
            }
            return StatusCode(StatusCodes.Status204NoContent);
        }

        #endregion

        #region Post methods
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] viewModel.MeasurementTypeViewModel model)
        {
            try
            {
                if (model == null)
                {
                    return StatusCode(StatusCodes.Status400BadRequest, "model state is null");
                }
                var entityToInsert = _mapper.Map<entity.MeasurementTypeEntity>(model);


                entityToInsert.MeasurementTypeCategory = (int)Core.CommonEnums.MeasurementTypeCategory.TailorSpecificMeasurementType;
                entityToInsert.TailorIdentityUserId = HttpContext.User.GetUserTailorId();

                //check if name already exsits 
               var isAlreadyExists = await  this._measurementTypeRepository.GetWhereAsync(@"SELECT * FROM MeasurementType  
                                                                      WHERE MeasurementTypeName = @MeasurementTypeName 
                                                                      AND TailorIdentityUserId = @TailorIdentityUserId", 
                                                                      new { MeasurementTypeName = entityToInsert.MeasurementTypeName,
                                                                          TailorIdentityUserId = entityToInsert.TailorIdentityUserId });

                if(isAlreadyExists!= null && isAlreadyExists.Any())
                {
                    return StatusCode(StatusCodes.Status400BadRequest, "MeasurementTypeName already exists");

                }
                var result = await this._measurementTypeRepository.InsertAsync(entityToInsert);
                if (result.HasValue && result.Value > 0)
                {
                    model.MeasurementTypeId = result.Value;
                    return CreatedAtRoute("GetMeasurementType", new { id = model.MeasurementTypeId }, model);
                }
                return StatusCode(StatusCodes.Status400BadRequest);
            }
            catch (Exception ex )
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
        #endregion

        #region Put methods
        [HttpPut]
        public async Task<IActionResult> Put([FromBody] viewModel.MeasurementTypeViewModel model)
        {
            try
            {
                if (model == null)
                {
                    return StatusCode(StatusCodes.Status400BadRequest);
                }
                var entityToUpdate = _mapper.Map<entity.MeasurementTypeEntity>(model);

                entityToUpdate.MeasurementTypeCategory = (int)Core.CommonEnums.MeasurementTypeCategory.TailorSpecificMeasurementType;
                entityToUpdate.TailorIdentityUserId = HttpContext.User.GetUserTailorId();

                var result = await this._measurementTypeRepository.UpdateAsync(entityToUpdate);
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
        [HttpPatch("{id}", Name = "PatchMeasurementType")]
        public async Task<IActionResult> PatchMeasurementType([FromRoute]int id, [FromBody]JsonPatchDocument<viewModel.MeasurementTypeViewModel> patchDocument)
        {
            try
            {
                if (patchDocument == null || id <= 0)
                {
                    return BadRequest();
                }
                var infoFromDb = await this._measurementTypeRepository.GetByIdAsync(id);
                if (infoFromDb == null)
                {
                    return StatusCode(StatusCodes.Status404NotFound);
                }
                var model = _mapper.Map<viewModel.MeasurementTypeViewModel>(infoFromDb);
                patchDocument.ApplyTo(model);
                var entityToUpdate = _mapper.Map<entity.MeasurementTypeEntity>(model);
                var result = await this._measurementTypeRepository.UpdateAsync(entityToUpdate);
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

        [HttpDelete("{id}", Name = "DeleteMeasurementType")]
        public async Task<IActionResult> Delete([FromRoute]int id)
        {
            try
            {
                if (id <= 0)
                {
                    StatusCode(StatusCodes.Status400BadRequest, "id must be greater then zero");
                }
                var result = await this._measurementTypeRepository.DeleteByIdAsync(id);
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