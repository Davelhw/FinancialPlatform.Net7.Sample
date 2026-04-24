// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
#nullable disable

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.Encodings.Web;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using FinancialPlatform.Web.Data;
using FinancialPlatform.Web.Helpers;
using FinancialPlatform.Web.Models.User;
using FinancialPlatform.Web.Services;

namespace FinancialPlatform.Web.Areas.Identity.Pages.Account
{
    public class RegisterModel : PageModel
    {
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IUserStore<ApplicationUser> _userStore;
        private readonly ILogger<RegisterModel> _logger;
        private readonly IEmailService _emailService;
        private readonly ICommonUtility _commonUtility;

        public RegisterModel(
            UserManager<ApplicationUser> userManager,
            IUserStore<ApplicationUser> userStore,
            SignInManager<ApplicationUser> signInManager,
            ILogger<RegisterModel> logger,
            IEmailService emailService,
            ICommonUtility commonUtility)
        {
            _userManager = userManager;
            _userStore = userStore;
            _signInManager = signInManager;
            _logger = logger;
            _emailService = emailService;
            _commonUtility = commonUtility;
        }

        /// <summary>
        ///     This API supports the ASP.NET Core Identity default UI infrastructure and is not intended to be used
        ///     directly from your code. This API may change or be removed in future releases.
        /// </summary>
        [BindProperty]
        public EmailRegisterDto Input { get; set; }

        public string ReferralCode { set; get; } = string.Empty;

        /// <summary>
        ///     This API supports the ASP.NET Core Identity default UI infrastructure and is not intended to be used
        ///     directly from your code. This API may change or be removed in future releases.
        /// </summary>
        public string ReturnUrl { get; set; }

        /// <summary>
        ///     This API supports the ASP.NET Core Identity default UI infrastructure and is not intended to be used
        ///     directly from your code. This API may change or be removed in future releases.
        /// </summary>
        // public IList<AuthenticationScheme> ExternalLogins { get; set; }

        /// <summary>
        ///     This API supports the ASP.NET Core Identity default UI infrastructure and is not intended to be used
        ///     directly from your code. This API may change or be removed in future releases.
        /// </summary>

        public async Task OnGetAsync(string r, string returnUrl = null)
        {
            ReturnUrl = returnUrl;
            //ExternalLogins = (await _signInManager.GetExternalAuthenticationSchemesAsync()).ToList();

            if (!string.IsNullOrEmpty(r))
            {
                var parent = await _userManager.Users.SingleOrDefaultAsync(x => x.ReferralCode == r);

                if (parent == null)
                {
                    _logger.LogError("Invalid Referral!", $"Invalid Referral Code {Input.ReferralCode}");
                    ModelState.AddModelError(string.Empty, $"Invalid Referral Code {Input.ReferralCode}");
                }

                ReferralCode = r;
            }
        }

        public async Task<IActionResult> OnPostAsync(string returnUrl = null)
        {
            returnUrl ??= Url.Content("~/");
            string defaultParentId = "ffba0a63-20c9-40fd-b329-057eca20fefc";

            //ExternalLogins = (await _signInManager.GetExternalAuthenticationSchemesAsync()).ToList();
            if (ModelState.IsValid)
            {
                var user = CreateUser();

                if (!String.IsNullOrEmpty(Input.ReferralCode))
                {
                    var parent = await _userManager.Users.SingleOrDefaultAsync(x => x.ReferralCode == Input.ReferralCode);

                    if (parent == null)
                    {
                        _logger.LogError("Invalid Referral!", $"Invalid Referral Code {Input.ReferralCode}");
                        ModelState.AddModelError(string.Empty, $"Invalid Referral Code {Input.ReferralCode}");
                        return Page();
                    }
                    else
                    {
                        user.ParentID = parent.Id;
                    }
                }
                else
                {
                    user.ParentID = defaultParentId;
                }

                user.ReferralCode = _commonUtility.GenerateUniqueId();
                user.Email = Input.Email;
                user.NickName = Input.Nickname;
                user.CreatedDateTime = DateTime.Now;

                await _userStore.SetUserNameAsync(user, Input.Email, CancellationToken.None);
                //await _emailStore.SetEmailAsync(user, Input.Email, CancellationToken.None);
                var result = await _userManager.CreateAsync(user, Input.Password);

                if (result.Succeeded)
                {
                    _logger.LogInformation("User created a new account with password.");

                    var userId = await _userManager.GetUserIdAsync(user);
                    var code = await _userManager.GenerateEmailConfirmationTokenAsync(user);
                    code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(code));
                    var callbackUrl = Url.Page(
                        "/Account/ConfirmEmail",
                        pageHandler: null,
                        values: new { area = "Identity", userId = userId, code = code, returnUrl = returnUrl },
                        protocol: Request.Scheme);

                    string EmailSubject = "FinancialPlatform Registration Confirmation.";
                    string EmailContent = $"Dear {Input.Nickname},<br/><br/>";
                    EmailContent += "Thank you for registering with FinancialPlatform.<br/><br/>";
                    EmailContent += "We’d like to confirm that your account was created successfully. Please click the link below.<br/><br/>";
                    EmailContent += "<a href='" + HtmlEncoder.Default.Encode(callbackUrl) + "'>Confirmation My Email</a>";
                    EmailContent += "<br/><br/>";
                    EmailContent += "If you experience any issues logging into your account, please contact customer service.<br/><br/>";
                    EmailContent += "Yours sincerely,<br/>FinancialPlatform Team";

                    await _emailService.SendAsync(Input.Email, EmailSubject, EmailContent);

                    //await _emailSender.SendEmailAsync(Input.Email, "Confirm your email",
                    //    $"Please confirm your account by <a href='{HtmlEncoder.Default.Encode(callbackUrl)}'>clicking here</a>.");

                    if (_userManager.Options.SignIn.RequireConfirmedAccount)
                    {
                        if (returnUrl == "/")
                        {
                            return RedirectToPage("RegisterConfirmation", new { email = Input.Email, returnUrl });
                        }
                        else
                        {
                            await _signInManager.SignInAsync(user, isPersistent: false);
                            return LocalRedirect(returnUrl);
                        }
                    }
                    else
                    {
                        await _signInManager.SignInAsync(user, isPersistent: false);
                        return LocalRedirect(returnUrl);
                    }
                }
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
            }

            // If we got this far, something failed, redisplay form
            return Page();
        }

        private ApplicationUser CreateUser()
        {
            try
            {
                return Activator.CreateInstance<ApplicationUser>();
            }
            catch
            {
                throw new InvalidOperationException($"Can't create an instance of '{nameof(ApplicationUser)}'. " +
                    $"Ensure that '{nameof(ApplicationUser)}' is not an abstract class and has a parameterless constructor, or alternatively " +
                    $"override the register page in /Areas/Identity/Pages/Account/Register.cshtml");
            }
        }

        //private IUserEmailStore<ApplicationUser> GetEmailStore()
        //{
        //    if (!_userManager.SupportsUserEmail)
        //    {
        //        throw new NotSupportedException("The default UI requires a user store with email support.");
        //    }
        //    return (IUserEmailStore<ApplicationUser>)_userStore;
        //}
    }
}
