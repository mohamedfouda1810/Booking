using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using WhiteLagoon.Application.Common.Interfaces;
using WhiteLagoon.Application.Common.Utility;
using WhiteLagoon.Domain.Entities;
using WhiteLagoon.Web.ViewModels;

namespace WhiteLagoon.Web.Controllers
{
    [Authorize(Roles =SD.Role_Admin)]
    public class AmenityController : Controller
    {
        private readonly IUnitOfWork _repo;

        public AmenityController(IUnitOfWork repo )
        {
            _repo = repo;
        }


  public IActionResult Index()
        {
            var Amenties = _repo.Amenity.GetAll(includeProperties: "Villa");
            return View(Amenties);
        }

        public IActionResult Create()
        {
            AmenityVM amenityvm = new()
            {

                VillaList = _repo.Villa.GetAll().Select(u => new SelectListItem
                {
                    Text = u.Name,
                    Value = u.Id.ToString()
                })
            };

            return View(amenityvm);
        }
        [HttpPost]
        public IActionResult Create(AmenityVM obj)
        {
 
            if (ModelState.IsValid )
            {

                 _repo.Amenity.Add(obj.Amenity);
                _repo.Save();
                TempData["success"] = "The Amenity Has Been Created Successfully";

                return RedirectToAction(nameof(Index));


            }
           
            obj.VillaList = _repo.Villa.GetAll().Select(u => new SelectListItem
            {
                Text = u.Name,
                Value = u.Id.ToString()
            });
            return View(obj);


        }
        public IActionResult Update(int id)
        {
            AmenityVM amenityvm = new()
            {

                VillaList = _repo.Villa.GetAll().Select(u => new SelectListItem
                {
                    Text = u.Name,
                    Value = u.Id.ToString()
                }),
                Amenity = _repo.Amenity.Get(u => u.Id == id)
            };
            if (amenityvm.Amenity == null) return RedirectToAction("Error", "Home");


            return View(amenityvm);

        }
        [HttpPost]
        public IActionResult Update(AmenityVM obj)
        {

            if (ModelState.IsValid)
            {

               _repo.Amenity.Update(obj.Amenity);
                _repo.Save();
                TempData["success"] = "The Amenity Has Been Updated Successfully";

                return RedirectToAction(nameof(Index));


            }

            obj.VillaList = _repo.Villa.GetAll().Select(u => new SelectListItem
            {
                Text = u.Name,
                Value = u.Id.ToString()
            });
            return View(obj);



        }
        public IActionResult Delete(int id)
        {
            AmenityVM amenityvm = new()
            {

                VillaList = _repo.Villa.GetAll().Select(u => new SelectListItem
                {
                    Text = u.Name,
                    Value = u.Id.ToString()
                }),
                Amenity =_repo.Amenity.Get(u => u.Id == id)
            };
            if (amenityvm.Amenity == null) return RedirectToAction("Error", "Home");


            return View(amenityvm);

        }
        [HttpPost]
        public IActionResult Delete(AmenityVM obj)
        {
                Amenity? objFromDb=_repo.Amenity
                .Get(u=>u.Id==obj.Amenity.Id);
            if (objFromDb is not null)
            {
                _repo.Amenity.Remove(objFromDb);
                _repo.Save();
                TempData["success"] = "The Amenity Has Been Deleted Successfully";

                return RedirectToAction(nameof(Index));

            }
            TempData["eerror"] = " Error Has Been Happened ";

            return View();




        }
    }
}
