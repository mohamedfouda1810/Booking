using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WhiteLagoon.Application.Common.Interfaces;
using WhiteLagoon.Domain.Entities;
using WhiteLagoon.Infrastructure.Data;

namespace WhiteLagoon.Web.Controllers
{
    [Authorize]
     public class VillaController : Controller
     {

        private readonly IUnitOfWork _repo;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public VillaController(IUnitOfWork repo, IWebHostEnvironment webHostEnvironment )
        {
            _repo = repo;
            _webHostEnvironment = webHostEnvironment;
        }




        public IActionResult Index()
        {
            var villas = _repo.Villa.GetAll();

            return View(villas);
        }
        public IActionResult Create( )
        {
           return View();   
        }
        [HttpPost]
        public IActionResult Create(Villa villa  )
        {
            if (ModelState.IsValid)
            {
                if (villa.Image !=null)
                {
                    string fileName=Guid.NewGuid().ToString()+Path.GetExtension(villa.Image.FileName);  
                    string imagePath=Path.Combine(_webHostEnvironment.WebRootPath, @"images\Villa");
                    using (var filestream = new FileStream(Path.Combine(imagePath, fileName), FileMode.Create))
                      villa.Image.CopyTo(filestream);  
                   
                    villa.ImageUrl=@"\images\Villa\"+ fileName;
                    
                }
                else
                {
                    villa.ImageUrl = "https://placehold.co/600x401";

                }

                _repo.Villa.Add(villa);
            _repo.Save();
                TempData["success"] = "The Villa Has Been Created Successfully";

                return RedirectToAction(nameof(Index));

            }
            TempData["error"] = "The Villa can't be  Created Successfully";

            return View();  
        }


        public  IActionResult Update(int id)
        {
            var obj =   _repo.Villa.Get(x => x.Id == id);
            if (obj == null) return RedirectToAction("Error", "Home");
            return View(obj);
        }
        [HttpPost]
        public  IActionResult  Update(int id, Villa villa)
        {
            if (ModelState.IsValid)
            {

                if (villa.Image != null)
                {
                    string fileName = Guid.NewGuid().ToString() + Path.GetExtension(villa.Image.FileName);
                    string imagePath = Path.Combine(_webHostEnvironment.WebRootPath, @"images\Villa");

                    if (!string.IsNullOrEmpty(villa.ImageUrl)) 
                    {
                        var oldImagePath=Path.Combine(_webHostEnvironment.WebRootPath, villa.ImageUrl.TrimStart('\\'));
                        if (System.IO.File.Exists(oldImagePath))
                        {
                            System.IO.File.Delete(oldImagePath);
                        }
                    }
                    using (var filestream = new FileStream(Path.Combine(imagePath, fileName), FileMode.Create))
                        villa.Image.CopyTo(filestream);

                    villa.ImageUrl = @"\images\Villa\" + fileName;

                }
             


                _repo.Villa.Update(villa);
                _repo.Save();
                TempData["success"] = "The Villa Has Been Updated Successfully";

                return RedirectToAction(nameof(Index));

            }
            TempData["error"] = "The Villa can't be  Updated Successfully";

            return View(villa);
        }
        public  IActionResult Delete(int id)
        {
            var obj = _repo.Villa.Get(x => x.Id == id);
            if (obj == null) return RedirectToAction("Error", "Home");
            return View(obj);
        }
        [HttpPost]
        public IActionResult Delete(int id, Villa villa)
        {
            if (!string.IsNullOrEmpty(villa.ImageUrl))
            {
                var oldImagePath = Path.Combine(_webHostEnvironment.WebRootPath, villa.ImageUrl.TrimStart('\\'));
                if (System.IO.File.Exists(oldImagePath))
                {
                    System.IO.File.Delete(oldImagePath);
                }
            }
            _repo.Villa.Remove(villa);
            _repo.Save();
            TempData["success"] = "The Villa Has Been Deleted Successfully";
                return RedirectToAction(nameof(Index));
 
   
        }
 
    }
}
