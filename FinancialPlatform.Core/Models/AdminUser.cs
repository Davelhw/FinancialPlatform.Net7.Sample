using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace FinancialPlatform.Core.Models
{
    public class AdminUser
    {
        [Key]
        public string AdmUID { get; set; }

        [MaxLength(450)]
        public string AdmUsername { get; set; }

        public string AdmPassword { get; set; }

        [MaxLength(450)]
        public string AdmCallName { get; set; }
        public DateTime AdmCreatedDt { get; set; }
        public AdminRole AdmRole { get; set; }
        public UserStatus AdmUStatus { get; set; }
        public string Token { get; set; }
    }

    public enum AdminRole
    {
        SuperAdmin,
        Admin,
        Officer,
        Helpdesk
    }

    public enum UserStatus
    {
        Active,
        Suspended,
        Diabled,
        MarkDeleted
    }
}
