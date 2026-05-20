using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.Entities
{

    public class BlogComment
    {
        [Key]
        public int BlogCommentID { get; set; }

        public string Content { get; set; }

        public DateTime CommentDate { get; set; }

        public int BlogID { get; set; }
        public Blog Blog { get; set; }
    }

}
