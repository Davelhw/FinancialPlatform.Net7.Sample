using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinancialPlatform.Core.Models
{
    public class TopUpStatusModel
    {
        [Key]
        public string TopUpStatus { get; set; }
        public string TopUpStatusDesc { get; set; }
        public Int16 Seq { get; set; }
        public Int16 IsActive { get; set; }
        public string ActionType { get; set; }
    }
}
