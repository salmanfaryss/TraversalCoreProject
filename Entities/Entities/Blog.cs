using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.Entities
{
    public class Blog
    {
        [Key]
        public int BlogID { get; set; }

        public string Title { get; set; }

        public string CoverImage { get; set; }

        public string Content { get; set; }

        public DateTime CreateDate { get; set; }

        public bool Status { get; set; }

        public List<BlogComment> BlogComments { get; set; }
    }
}
