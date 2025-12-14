    using System;
using System.Collections.Generic;

namespace API_TinTuc.Models
{
    public partial class Source
    {
        public Source()
        {
            Articles = new HashSet<Article>();
        }

        public int SourceId { get; set; }
        public string Name { get; set; } = null!;
        public string? Link { get; set; }

        public virtual ICollection<Article> Articles { get; set; }
    }
}
