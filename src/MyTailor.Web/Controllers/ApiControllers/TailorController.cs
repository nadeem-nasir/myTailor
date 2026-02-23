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
namespace MyTailor.Web.Controllers.ApiControllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TailorController : BaseApiController
    {
        private readonly IMapper _mapper;
        private readonly ILogger<TailorController> _logger;
        private readonly ITailorBusinessInfoRepository _tailorBusinessInfoRepository;
        private readonly UserManager<MyTailorIdentityUser> _userManager;

        public TailorController(IMapper mapper, ILogger<TailorController> logger, ITailorBusinessInfoRepository tailorBusinessInfoRepository,
             UserManager<MyTailorIdentityUser> userManager)
        {
            _userManager = userManager;
            _mapper = mapper;
            _logger = logger;
            _tailorBusinessInfoRepository = tailorBusinessInfoRepository;
        }

        #region Get Methods
        [HttpGet(Name = "GetTailorBusinessInfo")]
        public async Task<IActionResult> GetById()
        {
            try
            {
                //ToDo: add user name, first name etc 
                var tailorId = HttpContext.User.GetUserTailorId();

                var retResult = await this._tailorBusinessInfoRepository.GetByIdAsync(tailorId);
                if (retResult == null)
                {
                    return StatusCode(StatusCodes.Status404NotFound);
                }
                var model = _mapper.Map<viewModel.TailorBusinessInfoViewModel>(retResult);
                return Ok(model);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [AllowAnonymous]
        [HttpGet("{pageNumber}/{rowsPerPage}/{latitude:double?}/{longitude:double?}", Name = "GetTailorPageListAsync")]
        public async Task<IActionResult> GetPageListAsync([FromRoute] int pageNumber, int rowsPerPage, double latitude, double longitude)
        {
            var retResult = await this._tailorBusinessInfoRepository.GetByNearLocationsAsync(pageNumber, rowsPerPage, latitude, longitude, 25);
            var model = _mapper.Map<IEnumerable<viewModel.TailorBusinessInfoViewModel>>(retResult);
            if (model != null && model.Count() > 0)
            {
                var pagedResult = new viewModel.PagedResult<viewModel.TailorBusinessInfoViewModel>(model, pageNumber, rowsPerPage, (retResult.FirstOrDefault().TotalRows));
                return new OkObjectResult(pagedResult);
            }
            return StatusCode(StatusCodes.Status204NoContent);
        }
        #endregion
        #region Post methods

        #endregion
        #region Put methods
        [HttpPut]
        public async Task<IActionResult> Put([FromBody] viewModel.TailorBusinessInfoViewModel model)
        {
            try
            {
                if (model == null)
                {
                    return StatusCode(StatusCodes.Status400BadRequest);
                }
                if (model.IdentityUserId <= 0)
                {
                    model.IdentityUserId = HttpContext.User.GetUserTailorId();
                }
                var entityToUpdate = _mapper.Map<entity.TailorBusinessInfoEntity>(model);
                var result = await this._tailorBusinessInfoRepository.UpdateAsync(entityToUpdate);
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
        #region Put methods
        //Update tailor location 
        [HttpPut("location/{latitude}/{longitude}")]
        public async Task<IActionResult> UpdateTailorLocation([FromRoute]double latitude, [FromRoute]double longitude)
        {
            try
            {
                var identityUserId = HttpContext.User.GetUserTailorId();
                var result = await this._tailorBusinessInfoRepository.UpdateTailorLocationAsync(identityUserId, latitude, longitude);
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
        [HttpPut("block/{id}")]
        public async Task<IActionResult> BlockUser([FromRoute] int id)
        {
            if (id <= 0)
            {
                return BadRequest("Id is required");
            }
            MyTailorIdentityUser appUser = await _userManager.FindByIdAsync(id.ToString());
            if (appUser == null)
            {
                return NotFound(id);
            }
            var result = await _userManager.SetLockoutEnabledAsync(appUser, true);
            if (result.Succeeded)
            {
                result = await _userManager.SetLockoutEndDateAsync(appUser, DateTimeOffset.MaxValue);
                if (result.Succeeded)
                {
                    return NoContent();
                }
            }
            return BadRequest("The following errors occurred while locked out: " + string.Join(", ", result.Errors));
        }
        #endregion

        #region patch
        [HttpPatch(Name = "PatchTailorBusinessInfo")]
        public async Task<IActionResult> PatchTailorBusinessInfo([FromBody]JsonPatchDocument<viewModel.TailorBusinessInfoViewModel> patchDocument)
        {
            try
            {
                var identityUserId = HttpContext.User.GetUserTailorId();
                if (patchDocument == null || identityUserId <= 0)
                {
                    return BadRequest();
                }
                var infoFromDb = await this._tailorBusinessInfoRepository.GetByIdAsync(identityUserId);
                if (infoFromDb == null)
                {
                    return StatusCode(StatusCodes.Status404NotFound);
                }
                var model = _mapper.Map<viewModel.TailorBusinessInfoViewModel>(infoFromDb);
                patchDocument.ApplyTo(model);
                var entityToUpdate = _mapper.Map<entity.TailorBusinessInfoEntity>(model);
                var result = await this._tailorBusinessInfoRepository.UpdateAsync(entityToUpdate);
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
        #endregion
    }
}

//[HttpPost]
//public async Task<IActionResult> Create([FromBody] viewModel.TailorBusinessInfoViewModel model)
//{
//    try
//    {
//        if (model == null)
//        {
//            return StatusCode(StatusCodes.Status400BadRequest, "model state is null");
//        }
//        var entityToInsert = _mapper.Map<entity.TailorBusinessInfoEntity>(model);
//        var result = await this._tailorBusinessInfoRepository.InsertAsync(entityToInsert);
//        if (result.HasValue && result.Value > 0)
//        {
//            model.IdentityUserId = result.Value;
//            return CreatedAtRoute("GetTailorBusinessInfo", new { id = model.IdentityUserId }, model);
//        }
//        return StatusCode(StatusCodes.Status400BadRequest);
//    }
//    catch (Exception ex)
//    {
//        return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
//    }
//}
//http://www.spyriadis.net/2010/07/calculate-distance-between-locations-in-sql-server-2008-using-geography/
//TailorBusinessInfoEntity
//Different kinds of reports 
//New orders, new customers 
//like a tailor dashboard
//TailorWorker
//var t = await _tailorBusinessInfoRepository.GetByNearLocationsAsync(1, 20, 59.313798, 18.071855, 50);
//_logger.LogInformation("From city controller");