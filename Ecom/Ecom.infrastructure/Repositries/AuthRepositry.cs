using Ecom.core.DTO;
using Ecom.core.Entites;
using Ecom.core.Interfaces;
using Ecom.core.Services;
using Ecom.core.Sharing;
using Ecom.infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecom.infrastructure.Repositries
{
    public class AuthRepositry : IAuth
    {
        private readonly UserManager<AppUser> userManager;

        private readonly IEmailService emailService;
        private readonly SignInManager<AppUser> signInManager;
        private readonly IGenerateToken generateToken;
        private readonly AppDbContext context;
        public AuthRepositry(UserManager<AppUser> userManager, IEmailService emailService, SignInManager<AppUser> signInManager, IGenerateToken generateToken,  AppDbContext context)
        {
            this.userManager = userManager;
            this.emailService = emailService;
            this.signInManager = signInManager;
            this.generateToken = generateToken;
            this.context = context;
        }
        public async Task<string>RegisterAsync(RegisterDto registerDto)
        {
            if (registerDto==null)
            {
                return null;
            }
            if (await userManager.FindByNameAsync(registerDto.UserName) is not null)
            {
                return "this userName is already registerd";
                
            }
            if (await userManager.FindByEmailAsync(registerDto.Email) is not null)
            {
                return "this Email is already registerd";

            }
            AppUser user = new ()
            {
                Email = registerDto.Email,
                UserName=registerDto.UserName,
                Displayname=registerDto.DisplayName
            };
            var result = await userManager.CreateAsync(user,registerDto.Password);
            if (result.Succeeded is not true)
            {
                return result.Errors.ToList()[0].Description;
            }
            //send active Email
            string token = await userManager.GenerateEmailConfirmationTokenAsync(user);
            await SendEmail(user.Email, token, "active", "ActiveEmail", "Please active your Email, Click on button to Active");
            
            return "done";

        }
        public async Task SendEmail(string email,string code,string component,string subject,string message)
        {

            var result = new EmailDTO(email, "yosabmena2002@gmail.com"
                , subject,
                EmailStringBody
                .send(email, code, component, message));
             await emailService.SendEmail(result);
        }

        public async Task<string> LoginAsync(LoginDTO login)
        {
            if (login==null)
            {
                return null;
            }
            var finduser= await userManager.FindByEmailAsync(login.Email);
            if (!finduser.EmailConfirmed)
            {
                string token = await userManager.GenerateEmailConfirmationTokenAsync(finduser);
                await SendEmail(finduser.Email, token, "active", "ActiveEmail", "Please active your Email, Click on button to Active");
                return " Please confirem your email first , we have send activat to your E-mail";
            }
            var result = await signInManager.CheckPasswordSignInAsync(finduser, login.Password, true);
            if (result.Succeeded)
            {
                return generateToken.GetAndCreatToken(finduser);
            }

            return "Please check your email and password, something went rong";
        }
        public async Task<bool> SendEmailForForgetPassword(string email)
        {

            var findUser=await userManager.FindByEmailAsync(email);
            if(findUser is null)
            {
                return false;
            }
            var token= await userManager.GeneratePasswordResetTokenAsync(findUser);
            await SendEmail(findUser.Email, token, "Reset-Password", "Reset password", " Click on button to reset your password");
            return true;


        }
        public async Task<string> ResetPassword(RestPasswordDTO restPassword)
        {
            var findUser = await userManager.FindByEmailAsync(restPassword.Email);
            if ( findUser is  null)
            {
                return null;

            }
            var result = await userManager.ResetPasswordAsync(findUser, restPassword.Token, restPassword.Password);
            if (result.Succeeded) { 
                return "done";
            }
            return result.Errors.ToList()[0].Description;

        }

        public async Task<bool> ActiveAccount(ActiveAccountDTO accountDTO)
        {
            var findUser=await userManager.FindByEmailAsync(accountDTO.Email);
            if (findUser is null)
            {
                return false;

            }
            var result = await userManager.ConfirmEmailAsync(findUser, accountDTO.Token);
            if (result.Succeeded)
            {
                return true;
            }
            var token= await userManager.GenerateEmailConfirmationTokenAsync(findUser);

            await SendEmail(findUser.Email, token, "active", "ActiveEmail", "Please active your Email, Click on button to Active");
            
            return false;

        }

        
        public async Task<bool> UpdateAddress(string email, Address address)
        {
            var findUser= await userManager.FindByEmailAsync(email);
            if (findUser is null) { 
                return false;
            }
            var Myaddress = await context.Addresses.AsNoTracking().FirstOrDefaultAsync(m => m.AppUserID == findUser.Id);

            if (Myaddress is null) {
                address.AppUserID = findUser.Id;
            
                await context.Addresses.AddAsync(address);
            
            }
            else
            {

                address.Id = Myaddress.Id;
                address.AppUserID = findUser.Id;
                context.Addresses.Update(address);
                // context.Entry(Myaddress).State = EntityState.Detached;
                //address.Id = Myaddress.Id;
                //address.AppUserId = Myaddress.AppUserId;
                //context.Addresses.Update(address);

            }
            await context.SaveChangesAsync();
            return true;
        }

        public async Task<Address> getUserAddress(string email)
        {
            var User =await userManager.FindByEmailAsync(email);
            var address = await context.Addresses.FirstOrDefaultAsync(m=>m.AppUserID==User.Id);

            return address;

        }
    }
}
