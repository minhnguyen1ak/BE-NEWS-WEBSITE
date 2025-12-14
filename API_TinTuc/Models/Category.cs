using System;
using System.Collections.Generic;

namespace API_TinTuc.Models
{
    public partial class Category
    {
        public Category()
        {
            Articles = new HashSet<Article>();
        }

        public int CategoryId { get; set; }
        public string Name { get; set; } = null!;
        public string? Description { get; set; }

        public virtual ICollection<Article> Articles { get; set; }
    }
}
