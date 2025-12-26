using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Stripe;
using Stripe.Checkout;
using System.Security.Claims;
using WhiteLagoon.Application.Common.Interfaces;
using WhiteLagoon.Application.Common.Utility;
using WhiteLagoon.Domain.Entities;

namespace WhiteLagoon.Web.Controllers
{
    public class BookingController : Controller
    {
        private readonly IUnitOfWork _repo;

        public BookingController(IUnitOfWork repo)
        {
            _repo = repo;
        }
        [Authorize]

        public IActionResult Index()
        {
             return View();
        }


        [Authorize]
        public IActionResult FinalizeBooking(int villaId,DateOnly checkIndate,int nights)
        {
            //retrieve User's  Id 
            var claimsIdentity=(ClaimsIdentity)User.Identity;
            var userId=claimsIdentity.FindFirst(ClaimTypes.NameIdentifier).Value;

            ApplicationUser user = _repo.User.Get(u => u.Id==userId);


            Booking booking = new()
            {
                VillaId = villaId,
                Villa=_repo.Villa.Get(u=>u.Id==villaId,includeProperties:"VillaAmenity"),    
                CheckInDate = checkIndate,
                Nights = nights,
                CheckOutDate = checkIndate.AddDays(nights),
                UserId=userId,
                Phone=user.PhoneNumber,
                Email=user.Email,
                Name=user.Name


            };
            booking.TotalCost = booking.Villa.Price * nights;
            return View(booking);
        } 
        [Authorize]
        [HttpPost]
        public IActionResult FinalizeBooking (Booking booking )
        {
             var villa=_repo.Villa.Get(u=>u.Id==booking.VillaId); 
             booking.TotalCost =villa.Price * booking.Nights;
            
            booking.Status=SD.StatusPending;
            booking.BookingDate = DateOnly.FromDateTime(DateTime.Now);


            var villaNumberList = _repo.VillaNumber.GetAll().ToList();
            var bookedVillas = _repo.Booking.GetAll(u => u.Status == SD.StatusApproved ||
                u.Status == SD.StatusCheckedIn).ToList();

         int availableRooms = SD.VillaRoomsAvailable_Count
                    (villa.Id, villaNumberList, booking.CheckInDate, booking.Nights, bookedVillas);

                if(availableRooms == 0)
                {

                    TempData["error"] = "No Rooms Available for the Selected Dates";
                return RedirectToAction(nameof(FinalizeBooking), new
                { 
                    villaId = booking.VillaId,
                    checkIndate = booking.CheckInDate, 
                    
                    nights = booking.Nights 
                });    
            }

                _repo.Booking.Add(booking);
            _repo.Save();



             var domain = Request.Scheme+"://"+Request.Host.Value+"/";
           
            var options = new SessionCreateOptions
            {
            LineItems = new List<SessionLineItemOptions>(),


                Mode = "payment",
                SuccessUrl=domain+ $"booking/BookingConfirmation?bookingId={booking.Id}",
                CancelUrl=domain+ $"booking/FinalizeBooking?villaId={booking.VillaId}&checkInDate={booking.CheckInDate}&nights={booking.Nights}",
            };


            options.LineItems.Add(new SessionLineItemOptions
            {
                PriceData=new SessionLineItemPriceDataOptions
                {
                    UnitAmount=(long)(booking.TotalCost*100),
                    Currency="usd",
                    ProductData=new SessionLineItemPriceDataProductDataOptions
                    {
                        Name=villa.Name,
                        //Images=new List<string> { domain+villa.ImageUrl},

                    },
                },
                Quantity = 1,


            });

 
           var service = new SessionService();
            Session session=service.Create(options);
      


            _repo.Booking.UpdateStripePaymentID(booking.Id, session.Id,session.PaymentIntentId);
            _repo.Save();
            Response.Headers.Add("Location", session.Url);

            return new StatusCodeResult(303);
          }

        [Authorize]
        public IActionResult BookingConfirmation(int bookingId)
        { 
            Booking bookingFromDb=_repo.Booking.Get(u=>u.Id==bookingId,
                includeProperties:"User,Villa");
        if(bookingFromDb.Status==SD.StatusPending)
            {
               var service=new SessionService();
                Session session = service.Get(bookingFromDb.StripeSessionId);
                if (session.PaymentStatus.ToLower() == "paid")
                {
                    _repo.Booking.UpdateStatus(bookingFromDb.Id, SD.StatusApproved,bookingFromDb.VillaNumber);
                    _repo.Booking.UpdateStripePaymentID(bookingFromDb.Id, session.Id,session.PaymentIntentId);
                    _repo.Save();
                }
              
                  
            }   

            return View(bookingId);
        }


        [Authorize]
        public IActionResult BookingDetails(int bookingId) 
        
        {
            Booking bookingFromDb = _repo.Booking.Get(u => u.Id == bookingId,
              includeProperties: "User,Villa");

            if(bookingFromDb.VillaNumber== 0 && bookingFromDb.Status==SD.StatusApproved)
             {
                var availableVillaNumbers = AssignAvailableVillaNumberByVilla(bookingFromDb.VillaId);
                bookingFromDb.VillaNumbers = _repo.VillaNumber.GetAll(u => u.VillaId == bookingFromDb.VillaId
               && availableVillaNumbers.Any(x=>x==u.Villa_Number) ).ToList() ;
            }
                return View (bookingFromDb);
        }


        [HttpPost]
        [Authorize(Roles=SD.Role_Admin)]
        public IActionResult CheckIn(Booking booking)
        {
            
            _repo.Booking.UpdateStatus(booking.Id, SD.StatusCheckedIn, booking.VillaNumber);
             _repo.Save();
            TempData["success"] = "Booking Checked In Successfully";    
            return RedirectToAction(nameof(BookingDetails), new {bookingId=booking.Id});
        }
        
        [HttpPost]
        [Authorize(Roles=SD.Role_Admin)]
        public IActionResult CheckOut(Booking booking)
        {
            
            _repo.Booking.UpdateStatus(booking.Id, SD.StatusCompleted, booking.VillaNumber);
             _repo.Save();
            TempData["success"] = "Booking Completetd  Successfully";    
            return RedirectToAction(nameof(BookingDetails), new {bookingId=booking.Id});
        }    
        [HttpPost]
        [Authorize(Roles=SD.Role_Admin)]
        public IActionResult CancelBooking(Booking booking)
        {
            
            _repo.Booking.UpdateStatus(booking.Id, SD.StatusCancelled, 0);
             _repo.Save();
            TempData["success"] = "Booking Cancelled  Successfully";    
            return RedirectToAction(nameof(BookingDetails), new {bookingId=booking.Id});
        }
        private List<int> AssignAvailableVillaNumberByVilla(int villaId)
        {
            List<int> availableVillaNumbers = new ();
            var villaNumbers = _repo.VillaNumber.GetAll(u => u.VillaId == villaId);
            var checkInVilla = _repo.Booking.GetAll(u => u.VillaId == villaId && u.Status==SD.StatusCheckedIn)
                .Select(u=>u.VillaNumber);
            foreach (var villaNumber in villaNumbers)
            {
                if (!checkInVilla.Contains(villaNumber.Villa_Number))
                {
                    availableVillaNumbers.Add(villaNumber.Villa_Number);
                }
            }
            return availableVillaNumbers;
        }




        #region API Calls 
        [HttpGet]
        [Authorize]
        public IActionResult GetAll(string status )
        {
            IEnumerable<Booking> objBookings;

            if(User.IsInRole(SD.Role_Admin))
            {
                objBookings = _repo.Booking.GetAll(includeProperties: "User,Villa");
            }
            else
            {
                var claimsIdentity = (ClaimsIdentity)User.Identity;
                var userId = claimsIdentity.FindFirst(ClaimTypes.NameIdentifier).Value;
                objBookings = _repo.Booking.GetAll(u => u.UserId == userId, includeProperties: "User,Villa");
            }
            if(!string.IsNullOrEmpty(status))
            {
                objBookings = objBookings.Where(u => u.Status.ToLower() == status.ToLower());
            }
            return Json(new { data = objBookings });    

        }
        #endregion
    }
}
