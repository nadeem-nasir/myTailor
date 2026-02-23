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
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Identity;
using MyTailor.Web.Identity;

namespace MyTailor.Web.Controllers.ApiControllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : BaseApiController
    {
        private readonly IMapper _mapper;
        private readonly ILogger<UserController> _logger;
        private readonly IUserExtraInfoRepository _userExtraInfoRepository;
        private readonly UserManager<MyTailorIdentityUser> _userManager;
        public UserController(IMapper mapper, ILogger<UserController> logger, IUserExtraInfoRepository userExtraInfoRepository,
            UserManager<MyTailorIdentityUser> userManager)
        {
            _userManager = userManager;
            _mapper = mapper;
            _logger = logger;
            _userExtraInfoRepository = userExtraInfoRepository;
        }
        //User info
        //User extra info
        //Search tailor info
        //User measurement
        //User Dashboard 

        #region Get Methods
        [HttpGet(Name = "GetUserExtraInfo")]
        public async Task<IActionResult> GetById()
        {
            try
            {
                //ToDo: add user name, first name etc 

                var id = HttpContext.User.GetUserId();
                //_logger.LogInformation("From UserExtraInfo controller");
                var retResult = await this._userExtraInfoRepository.GetByIdAsync(id);
                if (retResult == null)
                {
                    return StatusCode(StatusCodes.Status404NotFound);
                }
                var model = _mapper.Map<viewModel.UserExtraInfoViewModel>(retResult);
                return new OkObjectResult(model);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
                
        #endregion

        #region Post methods
        //[HttpPost]
        //public async Task<IActionResult> Create([FromBody] viewModel.UserExtraInfoViewModel model)
        //{
        //    try
        //    {
        //        if (model == null)
        //        {
        //            return StatusCode(StatusCodes.Status400BadRequest, "model state is null");
        //        }
        //        var countryId = HttpContext.User.GetUserCountryId();
        //        if (model.CountryId <= 0)
        //        {
        //            model.CountryId = countryId;
        //        }
        //        var entityToInsert = _mapper.Map<entity.UserExtraInfoEntity>(model);
        //        var result = await this._userExtraInfoRepository.InsertAsync(entityToInsert);
        //        if (result.HasValue && result.Value > 0)
        //        {
        //            model.IdentityUserId = result.Value;
        //            return CreatedAtRoute("GetUserExtraInfo", new { id = model.IdentityUserId }, model);
        //        }
        //        return StatusCode(StatusCodes.Status400BadRequest);
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
        //    }
        //}

        #endregion
        #region Put methods
        [HttpPut]
        public async Task<IActionResult> Put([FromBody] viewModel.UserExtraInfoViewModel model)
        {
            try
            {
                if (model == null)
                {
                    return StatusCode(StatusCodes.Status400BadRequest);
                }
                 if(model.IdentityUserId <= 0)
                {
                    model.IdentityUserId = HttpContext.User.GetUserId();

                }
                var entityToUpdate = _mapper.Map<entity.UserExtraInfoEntity>(model);
                var result = await this._userExtraInfoRepository.UpdateAsync(entityToUpdate);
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
        [HttpPatch(Name = "PatchUserExtraInfo")]
        public async Task<IActionResult> PatchUserExtraInfo([FromBody]JsonPatchDocument<viewModel.UserExtraInfoViewModel> patchDocument)
        {
            try
            {
                
                    var identityUserId = HttpContext.User.GetUserId();
                if (patchDocument == null || identityUserId <= 0)
                {
                    return BadRequest();
                }
                var infoFromDb = await this._userExtraInfoRepository.GetByIdAsync(identityUserId);
                if (infoFromDb == null)
                {
                    return StatusCode(StatusCodes.Status404NotFound);
                }
                var model = _mapper.Map<viewModel.UserExtraInfoViewModel>(infoFromDb);
                patchDocument.ApplyTo(model);
                var entityToUpdate = _mapper.Map<entity.UserExtraInfoEntity>(model);
                var result = await this._userExtraInfoRepository.UpdateAsync(entityToUpdate);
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

        //[HttpDelete("{id}", Name = "DeleteUserExtraInfo")]
        //public async Task<IActionResult> Delete([FromRoute]int id)
        //{
        //    try
        //    {
        //        if (id <= 0)
        //        {
        //            StatusCode(StatusCodes.Status400BadRequest, "id must be greater then zero");
        //        }
        //        var result = await this._userExtraInfoRepository.DeleteByIdAsync(id);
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