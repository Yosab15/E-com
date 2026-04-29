using AutoMapper;
using Ecom.API.Helper;
using Ecom.core.DTO;
using Ecom.core.Entites;
using Ecom.core.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;


namespace Ecom.API.Controllers
{

    public class AccountController : BaseController
    {
        public AccountController(IUnitOfWork work, IMapper mapper) : base(work, mapper)
        {
        }
        [HttpGet("get-address-for-user")]
        [Authorize]
        public async Task<IActionResult> getAddress()
        {
            var emailClaim = User.FindFirst(ClaimTypes.Email);
            if (emailClaim == null)
            {
                return BadRequest(new ResponseAPI(400, "User email claim not found"));
            }

            var address = await work.Auth.getUserAddress(emailClaim.Value);

            var result=mapper.Map<ShipAddressDTO>(address);
            return Ok(result);
        }

        [HttpGet("IsUserAuth")]
        public async Task<IActionResult> IsUserAuth()
        {

            return User.Identity.IsAuthenticated ? Ok() : BadRequest();

        }

        //[Authorize]
        [Authorize]
        [HttpPut("update-address")]
        public async Task<IActionResult> updateAddress(ShipAddressDTO addressDTO) {

            var email = User.FindFirst(ClaimTypes.Email)?.Value;
            if (string.IsNullOrWhiteSpace(email))
            {
                return Unauthorized(new ResponseAPI(401, "User email claim not found"));
            }
            var address = mapper.Map<Address>(addressDTO);
            var result = await work.Auth.UpdateAddress(email, address);
            
            return result?Ok():BadRequest();
        
        
        }


        [HttpPost("Register")]
        public async Task<IActionResult> register(RegisterDto registerDto)
        {
            var result = await work.Auth.RegisterAsync(registerDto);
            if (result != "done")
            {

                return BadRequest(new ResponseAPI(400,result));
                
            }
            return Ok( new ResponseAPI(200, result));


        }
        [HttpPost("Login")]
        public async Task<IActionResult> login(LoginDTO loginDTO)
        { 
            
            var result = await work.Auth.LoginAsync(loginDTO);

            if (result.StartsWith("Please")) {
                return BadRequest(new ResponseAPI(400,result));
            }



            Response.Cookies.Append("token", result, new CookieOptions
            {

                Secure = Request.IsHttps,
                HttpOnly = true,
                Domain = null,   // Changed to null for localhost
                Expires = DateTime.Now.AddDays(1),
                IsEssential = true,
                SameSite = SameSiteMode.None,
            });
            return Ok( new ResponseAPI(200));


        }
        [HttpPost("active-account")]
        public async Task<IActionResult> active(ActiveAccountDTO accountDTO)
        {
            var result = await work.Auth.ActiveAccount(accountDTO);
            return result ? Ok(new ResponseAPI(200)) : BadRequest(new ResponseAPI(400));

        }
        [HttpGet ("send-email-forget-password")]
        public async Task<IActionResult> forget(string email)
        {
            var result = await work.Auth.SendEmailForForgetPassword(email);
            return result ? Ok(new ResponseAPI(200)) : BadRequest(new ResponseAPI(400));

        }
        
        [HttpPost("reset-password")]
        public async Task<IActionResult> reset(RestPasswordDTO restPasswordDTO) {

            var result = await work.Auth.ResetPassword(restPasswordDTO);
            if (result=="done")
            {
                return Ok(new ResponseAPI(200));
            }
            return BadRequest(new ResponseAPI(400, result));


        }


    }
}
