using System;
using System.Collections.Generic;
using System.Text;

namespace TreeGridSample
{
    public class ProjectTask
    {
        public int TaskID { get; set; }
        public int? ParentID { get; set; }
        public string Title { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int Progress { get; set; }
        public bool IsCompleted { get; set; }
        public string Priority { get; set; } = string.Empty;

    }
}
