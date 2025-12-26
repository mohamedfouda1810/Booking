using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Runtime.Serialization;
using WhiteLagoon.Application.Common.Interfaces;
using WhiteLagoon.Domain.Entities;
using WhiteLagoon.Infrastructure.Data;
using WhiteLagoon.Infrastructure.Repository;
using WhiteLagoon.Web.ViewModels;

namespace WhiteLagoon.Web.Controllers
{
    public class VillaNumberController : Controller
    {
        private readonly IUnitOfWork _repo;

        public VillaNumberController(IUnitOfWork repo)
        {
            _repo = repo;
        }
        public IActionResult Index()
        {
            var VillaNumbers = _repo.VillaNumber.GetAll(includeProperties: "Villa");
            return View(VillaNumbers);
        }

        public IActionResult Create()
        {
            VillaNumberVM villanumbervm = new()
            {

                VillaList = _repo.Villa.GetAll().Select(u => new SelectListItem
                {
                    Text = u.Name,
                    Value = u.Id.ToString()
                })
            };

            return View(villanumbervm);
        }
        [HttpPost]
        public IActionResult Create(VillaNumberVM obj)
        {
            bool roomNumberExists = _repo.VillaNumber.Any(u => u.Villa_Number == obj.VillaNumber.Villa_Number);

            if (ModelState.IsValid && !roomNumberExists)
            {

                 _repo.VillaNumber.Add(obj.VillaNumber);
                _repo.Save();
                TempData["success"] = "The VillaNumber Has Been Created Successfully";

                return RedirectToAction(nameof(Index));


            }
            if (roomNumberExists)
            {
                TempData["error"] = "The Villa Number Is already exists ";


            }
            obj.VillaList = _repo.Villa.GetAll().Select(u => new SelectListItem
            {
                Text = u.Name,
                Value = u.Id.ToString()
            });
            return View(obj);


        }
        public IActionResult Update(int villaNumberId)
        {
            VillaNumberVM villanumbervm = new()
            {

                VillaList = _repo.Villa.GetAll().Select(u => new SelectListItem
                {
                    Text = u.Name,
                    Value = u.Id.ToString()
                }),
                VillaNumber = _repo.VillaNumber.Get(u => u.Villa_Number == villaNumberId)
            };
            if (villanumbervm.VillaNumber == null) return RedirectToAction("Error", "Home");


            return View(villanumbervm);

        }
        [HttpPost]
        public IActionResult Update(VillaNumberVM obj)
        {

            if (ModelState.IsValid)
            {

               _repo.VillaNumber.Update(obj.VillaNumber);
                _repo.Save();
                TempData["success"] = "The VillaNumber Has Been Updated Successfully";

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
            VillaNumberVM villanumbervm = new()
            {

                VillaList = _repo.Villa.GetAll().Select(u => new SelectListItem
                {
                    Text = u.Name,
                    Value = u.Id.ToString()
                }),
                VillaNumber =_repo.VillaNumber.Get(u => u.Villa_Number == id)
            };
            if (villanumbervm.VillaNumber == null) return RedirectToAction("Error", "Home");


            return View(villanumbervm);

        }
        [HttpPost]
        public IActionResult Delete(VillaNumberVM obj)
        {
                VillaNumber? objFromDb=_repo.VillaNumber
                .Get(u=>u.Villa_Number==obj.VillaNumber.Villa_Number);
            if (objFromDb is not null)
            {
                _repo.VillaNumber.Remove(objFromDb);
                _repo.Save();
                TempData["success"] = "The VillaNumber Has Been Deleted Successfully";

                return RedirectToAction(nameof(Index));

            }
            TempData["eerror"] = " Error Has Been Happened ";

            return View();




        }
    }
}
