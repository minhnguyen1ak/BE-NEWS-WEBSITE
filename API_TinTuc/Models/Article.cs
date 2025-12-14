using System;
using System.Collections.Generic;

namespace API_TinTuc.Models
{
    public partial class Article
    {
        public Article()
        {
            ApprovalLogs = new HashSet<ApprovalLog>();
        }

        public int ArticleId { get; set; }
        public string Title { get; set; } = null!;
        public string? Summary { get; set; }
        public string? Content { get; set; }
        public DateTime? PublicationDate { get; set; }
        public DateTime? CreationDate { get; set; }
        public DateTime? ModificationDate { get; set; }
        public string? Status { get; set; }
        public int CategoryId { get; set; }
        public int AuthorId { get; set; }
        public int? SourceId { get; set; }

        public string? Image { get; set; } = null!;
        public virtual User Author { get; set; } = null!;
        public virtual Category Category { get; set; } = null!;
        public virtual Source? Source { get; set; }
        public virtual ICollection<ApprovalLog> ApprovalLogs { get; set; }
        public virtual ICollection<Comment> Comments { get; set; }
    }
}
