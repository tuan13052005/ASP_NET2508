using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlogSystem.Domain.Entities
{
    public class Tag
    {
        public int TagId { get; set; }
        public string TagName { get; set; } = null!;
        public string? TagDescription { get; set; }
        public string? TagSlug { get; set; }
        public byte IsActive { get; set; } = 1;
        public DateTime? CreatedAt { get; set; } = DateTime.Now;
        public DateTime? UpdatedAt { get; set; } = DateTime.Now;
    }
}
