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
//using MyTailor.Web.Extensions;
using MyTailor.Web.Identity;
using Microsoft.AspNetCore.Identity;
using MyTailor.Web.ViewModels.AccountViewModels;

namespace MyTailor.Web.Controllers.ApiControllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TailorWorkerController : BaseApiController
    {
        private readonly IMapper _mapper;
        private readonly ITailorWorkerRepository _tailorWorkerRepository;
        private readonly ILogger<TailorWorkerController> _logger;
        private readonly UserManager<MyTailorIdentityUser> _userManager;
        //private readonly IAccountManager _accountManager;
        private readonly IEmailSender _emailSender;
        public TailorWorkerController(IMapper mapper, ITailorWorkerRepository tailorWorkerRepository, ILogger<TailorWorkerController> logger
            , UserManager<MyTailorIdentityUser> userManager , IEmailSender emailSender)
        {
            _userManager = userManager;
            _emailSender = emailSender;
            this._mapper = mapper;
            this._tailorWorkerRepository = tailorWorkerRepository;
            _logger = logger;
            //_accountManager = accountManager;
        }

        #region Get Methods
        [HttpGet("{id}", Name = "GetTailorWorker")]
        public async Task<IActionResult> GetById([FromRoute]int id)
        {

            //this._tailorWorkerRepository.GetWhereAsync("SELECT * FROM TailorWorker WHERE TailorIdentityUserId =@TailorIdentityUserId", new { });

            try
            {
                //_logger.LogInformation("From city controller");
                var retResult = await this._tailorWorkerRepository.GetByIdAsync(id);
                if (retResult == null)
                {
                    return StatusCode(StatusCodes.Status404NotFound);
                }
                var model = _mapper.Map<viewModel.TailorWorkerViewModel>(retResult);
                return new OkObjectResult(model);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        [HttpGet(Name = "GetTailorWorkerByTailorId")]
        public async Task<IActionResult> GetById()
        {
            try
            {
                //get current user tailor id . tailor id added in claims when user logi in 
               var tailorId =  HttpContext.User.GetUserTailorId();
                var retResult = await this._tailorWorkerRepository.GetWhereAsync(tailorId);
                if (retResult == null)
                {
                    return StatusCode(StatusCodes.Status404NotFound);
                }
                var model = _mapper.Map<IEnumerable<viewModel.TailorWorkerViewModel>>(retResult);
                return new OkObjectResult(model);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }


        #endregion

        #region Post methods
        [HttpPost]
        [Authorize(Roles = "Tailor")]
        public async Task<IActionResult> Create([FromBody] RegisterViewModel model)
        {
            try
            {
                if (model == null)
                {
                    return StatusCode(StatusCodes.Status400BadRequest, "model state is null");
                }
                if (ModelState.IsValid)
                {
                    //Get Tailor user info 
                    var tailorIdentityUser =  await _userManager.GetUserAsync(HttpContext.User);
                    var tailorIdentityUserId = HttpContext.User.GetUserTailorId();
                    //Create the identity user 
                    var workerIdentityUser = new MyTailorIdentityUser
                    {
                        UserName = model.Email,
                        Email = model.Email,
                        FirstName = model.Firstname,
                        LastName = model.Lastname,
                        Mobile = model.Mobile,
                        CreatedDate = DateTime.UtcNow,
                        LastLoginDateTime = DateTime.UtcNow,
                        ExpiryDateTime = tailorIdentityUser.ExpiryDateTime, 
                    };
                    IdentityResult roleAddResult = null;
                    string userRole = "Tailorworker";
                    //Create the user and will fill up the Id automatically 
                    var result = await _userManager.CreateAsync(workerIdentityUser, model.Password);
                    if (result.Succeeded)
                    {
                        //specify worker role 
                        roleAddResult = await _userManager.AddToRoleAsync(workerIdentityUser, userRole);
                        if (roleAddResult.Succeeded)
                        {
                            viewModel.TailorWorkerViewModel tailorWorkerViewModel = new viewModel.TailorWorkerViewModel
                            {
                                WorkerIdentityUserId = workerIdentityUser.Id,
                                FirstName = model.Firstname,
                                LastName = model.Lastname,
                                Email = model.Email,
                                PhoneNumber1 = model.Mobile,
                                PhoneNumber2 = model.Mobile2,
                                CreatedDateTime = System.DateTime.UtcNow,
                                TailorIdentityUserId = tailorIdentityUserId
                            };
                            var entityToInsert = _mapper.Map<entity.TailorWorkerEntity>(tailorWorkerViewModel);
                            var WorkerEntityResult = await this._tailorWorkerRepository.InsertAsync(entityToInsert);
                            if (WorkerEntityResult.HasValue && WorkerEntityResult.Value > 0)
                            {
                                //send email 
                                //send email using events source 
                                tailorWorkerViewModel.WorkerIdentityUserId = WorkerEntityResult.Value;
                                return CreatedAtRoute("GetTailorWorker", new { id = tailorWorkerViewModel.WorkerIdentityUserId }, model);
                            }
                        }
                        else
                        {
                            return StatusCode(StatusCodes.Status500InternalServerError, roleAddResult.Errors);
                        }
                    }
                    else
                    {
                        return StatusCode(StatusCodes.Status500InternalServerError, result.Errors);
                    }
                    return StatusCode(StatusCodes.Status400BadRequest);
                }
                //Model state is not valid 
                return StatusCode(StatusCodes.Status400BadRequest, ModelState.GetModelErrors());
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        #endregion
        #region Put methods
        [HttpPut]
        public async Task<IActionResult> Put([FromBody] viewModel.TailorWorkerViewModel model)
        {
            try
            {
                if (model == null)
                {
                    return StatusCode(StatusCodes.Status400BadRequest);
                }
                if(model.WorkerIdentityUserId <= 0)
                {
                    return StatusCode(StatusCodes.Status400BadRequest, "Worker id required");

                }
                var entityToUpdate = _mapper.Map<entity.TailorWorkerEntity>(model);
                var result = await this._tailorWorkerRepository.UpdateAsync(entityToUpdate);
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
        [HttpPatch("{id}", Name = "PatchTailorWorker")]
        public async Task<IActionResult> PatchCity([FromRoute]int id, [FromBody]JsonPatchDocument<viewModel.TailorWorkerViewModel> patchDocument)
        {
            try
            {
                if (patchDocument == null || id <= 0)
                {
                    return BadRequest();
                }
                var infoFromDb = await this._tailorWorkerRepository.GetByIdAsync(id);
                if (infoFromDb == null)
                {
                    return StatusCode(StatusCodes.Status404NotFound);
                }
                var model = _mapper.Map<viewModel.TailorWorkerViewModel>(infoFromDb);
                patchDocument.ApplyTo(model);
                var entityToUpdate = _mapper.Map<entity.TailorWorkerEntity>(model);
                var result = await this._tailorWorkerRepository.UpdateAsync(entityToUpdate);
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

        [HttpDelete("{id}", Name = "DeleteTailorWorker")]
        public async Task<IActionResult> Delete([FromRoute]int id)
        {
            try
            {
                if (id <= 0)
                {
                    StatusCode(StatusCodes.Status400BadRequest, "id must be greater then zero");
                }
                var userToDelete = await _userManager.FindByIdAsync(id.ToString());
                if(userToDelete== null )
                {
                    return StatusCode(StatusCodes.Status404NotFound);
                }
                var result = await this._tailorWorkerRepository.DeleteByIdAsync(id);
                if (result)
                {
                    await _userManager.DeleteAsync(userToDelete);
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