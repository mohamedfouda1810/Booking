using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using WhiteLagoon.Application.Common.Interfaces;
using WhiteLagoon.Application.Common.Utility;
using WhiteLagoon.Web.Models;
using WhiteLagoon.Web.ViewModels;

namespace WhiteLagoon.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly IUnitOfWork _repo;

        public HomeController(IUnitOfWork repo)
        {
            _repo = repo;
        }
        public IActionResult Index()
        {
            HomeVM homevm = new() 
            {
                VillaList=_repo.Villa.GetAll(includeProperties:"VillaAmenity"),
                Nights=1,
                CheckInDate=DateOnly.FromDateTime(DateTime.Now),

            
            
            };   
            return View(homevm);
        }



        [HttpPost]
         public IActionResult GetVillasByDate(int nights, DateOnly checkInDate)
        {
            var villaList=_repo.Villa.GetAll(includeProperties:"VillaAmenity").ToList();
           var villaNumberList = _repo.VillaNumber.GetAll().ToList();   
            var bookedVillas = _repo.Booking.GetAll( u => u.Status == SD.StatusApproved ||
                u.Status == SD.StatusCheckedIn).ToList();  


            foreach (var villa in villaList)
            {
                int availableRooms = SD.VillaRoomsAvailable_Count
                    (villa.Id, villaNumberList, checkInDate, nights, bookedVillas);
            
             villa.IsAvailable = availableRooms > 0 ? true : false;
            }
            HomeVM homevm = new()
            {
                VillaList =villaList,
                Nights = nights,
                CheckInDate =checkInDate



            };
            return PartialView("_VillaList",homevm); 
        }

        public IActionResult Privacy()
        {
            return View();
        }


        public IActionResult Error()
        {
            return View();
        }
    }
}
