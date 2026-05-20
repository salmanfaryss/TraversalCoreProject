using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.Entities
{
    public class Message
    {
        [Key]
        public int MessageID { get; set; }

        public string Subject { get; set; }

        public string MessageBody { get; set; }

        public DateTime MessageDate { get; set; }

        public bool Status { get; set; }

        // Sender
        public int SenderID { get; set; }
        public AppUser SenderUser { get; set; }

        // Receiver
        public int ReceiverID { get; set; }
        public AppUser ReceiverUser { get; set; }
    }
}
