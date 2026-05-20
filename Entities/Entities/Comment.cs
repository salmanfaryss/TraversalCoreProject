using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.Entities
{
    public class Comment
    {
        [Key]
        public int CommentID { get; set; }

        public string Content { get; set; }

        public DateTime CommentDate { get; set; }

        public bool Status { get; set; }

        // User
        public int AppUserID { get; set; }
        public AppUser AppUser { get; set; }

        // Destination
        public int DestinationID { get; set; }
        public Destination Destination { get; set; }
    }
}
