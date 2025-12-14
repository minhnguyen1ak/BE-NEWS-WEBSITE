using System;
using System.Collections.Generic;

namespace API_TinTuc.Models
{
    public partial class ApprovalLog
    {
        public int LogId { get; set; }
        public int ArticleId { get; set; }
        public int ManagerId { get; set; }
        public string Action { get; set; } = null!;
        public DateTime? ActionDate { get; set; }
        public string? Notes { get; set; }

        public virtual Article Article { get; set; } = null!;
        public virtual User Manager { get; set; } = null!;
    }
}
