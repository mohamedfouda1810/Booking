using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WhiteLagoon.Domain.Entities;

namespace WhiteLagoon.Application.Common.Utility
{
    public class SD
    {
        public const string Role_Customer = "Customer";
        public const string Role_Admin = "Admin";



        public const string StatusPending = "Pending";
        public const string StatusApproved = "Approved";
        public const string StatusCheckedIn = "CheckedIn";
        public const string StatusCompleted = "Completed";
        public const string StatusCancelled = "Cancelled";
        public const string StatusRefunded = "Refunded";



        public static int VillaRoomsAvailable_Count(int villaId,
            List<VillaNumber> VillaNummberList, DateOnly checkInDate, int nights,
            List<Booking> Bookings)
        {
            List<int> bookingInDate = new();
            int finalAvailableRoomForAllNights = int.MaxValue;    
            var roomsInVilla = VillaNummberList.Where(v => v.VillaId == villaId).Count();

            for (int i = 0; i < nights; i++)
            {
                var villasBooked = Bookings.Where(b => b.VillaId == villaId &&
                    b.CheckInDate <= checkInDate.AddDays(i) &&
                    b.CheckOutDate > checkInDate.AddDays(i));

                foreach (var booking in villasBooked)
                {
                    if (!bookingInDate.Contains(booking.Id))
                    {
                        bookingInDate.Add(booking.Id);

                    }

                }
                var totalAvailableRooms = roomsInVilla - bookingInDate.Count;

                if (totalAvailableRooms <= 0)
                {
                    return 0; // No rooms available
                }
                else
                {
                    if (totalAvailableRooms < finalAvailableRoomForAllNights)
                    {
                        finalAvailableRoomForAllNights = totalAvailableRooms;
                    }    
                }

            }

            return finalAvailableRoomForAllNights;


        }
    }
}
