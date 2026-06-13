using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlogSystem.Domain.Entities
{
    public class Audislog
    {
        public int LogId { get; set; }
        public int? UserId { get; set; }
        public string? ActionLog { get; set; }
        public string? TargetLog { get; set; }
    }
}
