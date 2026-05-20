using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.Entities
{
    public enum ReservationStatus
    {
        Pending,
        Approved,
        Cancelled
    }
    public class Reservation
    {
        [Key]
        public int ReservationID { get; set; }

        public int AppUserID { get; set; }

        public AppUser AppUser { get; set; }

        public int DestinationID { get; set; }

        public Destination Destination { get; set; }

        public int PersonCount { get; set; }

        public DateTime ReservationDate { get; set; }

        public string Description { get; set; }

        public ReservationStatus Status { get; set; }
    }
}
