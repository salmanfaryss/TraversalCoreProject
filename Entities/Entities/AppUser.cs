
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Entities.Entities
{
   
        public class AppUser : IdentityUser<int>
        {
            public string Name { get; set; }

            public string Surname { get; set; }

            public string ImageUrl { get; set; }

            public string City { get; set; }

            public List<Reservation> Reservations { get; set; }

            public List<Comment> Comments { get; set; }

            public List<Message> SenderMessages { get; set; }

            public List<Message> ReceiverMessages { get; set; }
        }
    
}
