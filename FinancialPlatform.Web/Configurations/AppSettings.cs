using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FinancialPlatform.Web.Configurations
{
    public class AppSettings
    {
        public long FileSizeLimit { get; set; }
        public string StoredFilesPath { get; set; }

        public bool DefaultAllowInvite { get; set; }
        // refresh token time to live (in days), inactive tokens are
        // automatically deleted from the database after this time
        public int RefreshTokenTTL { get; set; }

        public string JwtSecret { get; set; }

        public string EmailFrom { get; set; }
        public string SmtpHost { get; set; }
        public string SmtpPass { get; set; }
        public int SmtpPort { get; set; }
        public string SmtpUser { get; set; }

        public int CheckMobileIsConfirmed { get; set; }

        public string SmsProvider { get; set; }

        public string SMSAPIName { get; set; }

        public string SampleSmsProviderApiKey { get; set; }

        public string SmsUrlPostFormat { get; set; }
        public int SMSValidMinutes { get; set; }

        public string SmsTemp_Reg_En { get; set; }

        public string SmsTemp_PwdReset_En { get; set; }

        public string SmsTemp_ChangeReq_En { get; set; }

        public string SmsTemp_Reg_Cn { get; set; }
        public string SmsTemp_PwdReset_Cn { get; set; }
        public string SmsTemp_ChangeReq_Cn { get; set; }

        public string SampleNotificationProviderApiUrl { get; set; }
        public string SampleNotificationProviderAccount { get; set; }
        public string SampleNotificationProviderApiKey { get; set; }
        public long SampleNotificationProviderSignId { get; set; }
        public long SampleNotificationProviderTemplateId_En { get; set; }
        public long SampleNotificationProviderTemplateId_Cn { get; set; }
    }
}
