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
using MyTailor.Core.CommonEnums;

namespace MyTailor.Web.Controllers.ApiControllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserDeviceController : BaseApiController
    {
        private readonly IMapper _mapper;
        private readonly ILogger<UserDeviceController> _logger;
        private readonly IUserExtraInfoRepository _userExtraInfoRepository;
        private readonly UserManager<MyTailorIdentityUser> _userManager;
        private readonly IUserDeviceRepository _userDeviceRepository;
        public UserDeviceController(IMapper mapper, ILogger<UserDeviceController> logger, IUserExtraInfoRepository userExtraInfoRepository,
            UserManager<MyTailorIdentityUser> userManager,
            IUserDeviceRepository userDeviceRepository)
        {
            _userManager = userManager;
            _mapper = mapper;
            _logger = logger;
            _userExtraInfoRepository = userExtraInfoRepository;
            _userDeviceRepository = userDeviceRepository;
        }


        [HttpGet("{id}", Name = "GetUserDevice")]
        public async Task<IActionResult> GetById([FromRoute]int id)
        {
            var item = await this._userDeviceRepository.GetByIdAsync(id);
            if (item == null)
            {
                return StatusCode(StatusCodes.Status404NotFound);
            }
            var model = _mapper.Map<viewModel.UserDeviceModel>(item);
            return new ObjectResult(model);
        }

        [HttpGet(Name = "GetUserDeviceByUserId")]
        public async Task<IActionResult> GetByUserId()
        {
            var user = HttpContext.User.GetUserId();
            var item = await this._userDeviceRepository.GetWhereAsync("SELECT * FROM UserDevice WHERE IdentityUserId =@IdentityUserId", new { IdentityUserId = user }); //.GetByIdentityUserIdAsync(user);
            if (item == null)
            {
                return StatusCode(StatusCodes.Status404NotFound);
            }
            return new ObjectResult(item);
        }



        [HttpPost]
        public async Task<IActionResult> Create([FromBody] viewModel.UserDeviceModel userDevice)
        {
            try
            {
                if (userDevice == null)
                {
                    return StatusCode(StatusCodes.Status400BadRequest);
                }
                var entityToInsert = _mapper.Map<entity.UserDeviceEntity>(userDevice);
                var userId = HttpContext.User.GetUserId();
                var userTailorId = HttpContext.User.GetUserTailorId();

                //IdentityUserId is tailor id 
                //userId is actual user id 

                var isAlreadyRegister = await this._userDeviceRepository.GetWhereAsync("SELECT * FROM UserDevice WHERE UserId =@UserId", new { UserId = userId });//GetByIdentityUserIdAsync(userDevice.IdentityUserId.Value);

                //await this._userDeviceRepository.GetWhereAsync("SELECT * FROM UserDevice WHERE UserDeviceRegistrationId =@UserDeviceRegistrationId", new { UserDeviceRegistrationId = entityToInsert.UserDeviceRegistrationId });//GetByUserDeviceRegistrationId(userDevice.UserDeviceRegistrationId);
                int? result = null;
                if (isAlreadyRegister == null || isAlreadyRegister.Count() <= 0)
                {
                    entityToInsert.UserTypesId = (int)UserTypes.Tailor;
                    entityToInsert.UserId = userId;
                    entityToInsert.UserDeviceRegistrationDate = System.DateTime.Now;
                    entityToInsert.IdentityUserId = userTailorId;
                    entityToInsert.UserPhoneNumber = "";
                    result = await this._userDeviceRepository.InsertAsync(entityToInsert);
                    if (result.HasValue && result.Value > 0)
                    {
                        userDevice.UserDeviceIdLocal = result.Value;
                        return CreatedAtRoute("GetUserDevice", new { id = userDevice.UserDeviceIdLocal }, userDevice);
                    }
                }
                else //update 
                {
                    entityToInsert.UserDeviceIdLocal = isAlreadyRegister.FirstOrDefault().UserDeviceIdLocal;
                    entityToInsert.UserTypesId = (int)UserTypes.Tailor; ;
                    entityToInsert.UserId =  userId;
                    entityToInsert.IdentityUserId = userTailorId;
                    entityToInsert.UserDeviceRegistrationDate = System.DateTime.Now;
                    entityToInsert.UserPhoneNumber = "";
                    var updateResult = await this._userDeviceRepository.UpdateAsync(entityToInsert);
                    if (updateResult)
                    {
                        userDevice.UserDeviceIdLocal = isAlreadyRegister.FirstOrDefault().UserDeviceIdLocal;
                        return CreatedAtRoute("GetUserDevice", new { id = userDevice.UserDeviceIdLocal }, userDevice);
                    }
                }
                return StatusCode(StatusCodes.Status400BadRequest);
            }
            catch (Exception ex )
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        [HttpPut]
        public async Task<IActionResult> Put([FromBody] viewModel.UserDeviceModel userDevice)
        {
            try
            {
                if (userDevice == null)
                {
                    return StatusCode(StatusCodes.Status400BadRequest);
                }
                var entityToUpdate = _mapper.Map<entity.UserDeviceEntity>(userDevice);
                var result = await this._userDeviceRepository.UpdateAsync(entityToUpdate);
                if (result)
                {
                    return StatusCode(StatusCodes.Status200OK);
                }
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }
    }
}