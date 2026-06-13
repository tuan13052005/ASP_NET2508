using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlogSystem.Domain.Entities
{
    public class Post
    {
        public int PostId { get; set; }
        public string Title { get; set; } = null!;
        public string? Slug { get; set; }
        public string? Thumbnail { get; set; }
        public string Content { get; set; } = null!;
        public string? Summary { get; set; }
        public int CategoryId { get; set; }
        public int AuthorId { get; set; }
        public int ViewCount { get; set; }
        public string? StatusPost { get; set; }
        public DateTime? CreatedAt { get; set; } = DateTime.Now;
        public DateTime? UpdatedAt { get; set; } = DateTime.Now;
        public DateTime? DeletedAt { get; set; }
    }
}
