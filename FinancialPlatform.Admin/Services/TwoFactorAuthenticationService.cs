using FinancialPlatform.Admin.Data;
using Microsoft.AspNetCore.Identity;

namespace FinancialPlatform.Admin.Services
{
    public interface ITwoFactorAuthenticationService
    {
        Task<string> EmailOtpCodeAsync(ApplicationUser appUser, string requestType);
        Task<bool> VerifyOtpAsync(ApplicationUser appUser, string otp);
    }

    public class TwoFactorAuthenticationService : ITwoFactorAuthenticationService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IEmailService _emailService;
        private readonly string TwoFactorProvider = "Email";

        public TwoFactorAuthenticationService(UserManager<ApplicationUser> userManager, IEmailService emailService)
        {
            _userManager = userManager;
            _emailService = emailService;
        }

        public async Task<string> EmailOtpCodeAsync(ApplicationUser appUser, string requestType)
        {

            string generateCode = await _userManager.GenerateTwoFactorTokenAsync(appUser, TwoFactorProvider);


            string EmailSubject = "Your Lord Of Leagues OTP";
            string EmailContent = $"Dear player,<br/><br/>";
            EmailContent += "We have received your " + requestType + " request.<br/><br/>";
            EmailContent += "<h2>The OTP Code is " + generateCode + " </h2><br/><br/><br/>";
            EmailContent += "The OTP will be expired in 5 minutes.<br/><br/>";
            EmailContent += "Yours sincerely,<br/>Lord Of Leagues Team";

            await _emailService.SendAsync(appUser.Email, EmailSubject, EmailContent);

            return generateCode;
        }

        public async Task<bool> VerifyOtpAsync(ApplicationUser appUser, string otp)
        {

            var result = await _userManager.VerifyTwoFactorTokenAsync(appUser, TwoFactorProvider, otp);

            return result;

        }

    }
}
