using DAL.Entities;
using DAL.Interfaces;
using HouseBooking.MVC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Xml.Linq;
using IHostingEnvironment = Microsoft.AspNetCore.Hosting.IHostingEnvironment;

namespace HouseBooking.MVC.Controllers
{
    public class AccommodationTypeController : Controller
    {
        //Only index hos no authorize attribute
        private IAccommodationTypeService _typeService;
        private readonly IHostingEnvironment _hostingEnvironment;
        public AccommodationTypeController(IAccommodationTypeService typeService, IHostingEnvironment hostingEnvironment)
        {
            _typeService = typeService;
            _hostingEnvironment= hostingEnvironment;
        }

        public IActionResult Index()
        {
            IList<AccommodationTypeViewModel> types = _typeService.GetAll()
                .Select(t => new AccommodationTypeViewModel{ Id = t.Id , Name = t.Name, BasePrice = t.BasePrice, Description = t.Description, MaxCapacity = t.MaxCapacity, ImageUrl= t.ImageUrl}).ToList();
            return View(types);
        }
        public IActionResult Details(int id)
        {
            AccommodationTypeViewModel model = new AccommodationTypeViewModel(_typeService.GetById(id));
            return View(model);
        }
        [Authorize(Policy = "AdminOnly")]
        [HttpGet]
        public IActionResult Update(int id)
        {
            UpdateAccommodationTypeViewModel model = new UpdateAccommodationTypeViewModel(_typeService.GetById(id));
            return View(model);
        }
        [Authorize(Policy = "AdminOnly")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Update(UpdateAccommodationTypeViewModel model, int id)
        {
            
            #region Img processing
            if (model.ImageFile != null)
            {
                var uniqueFileName = GetUniqueFileName(model.ImageFile.FileName);
                var uploads = Path.Combine(_hostingEnvironment.WebRootPath, "uploads");
                var filePath = Path.Combine(uploads, uniqueFileName);
                model.ImageFile.CopyTo(new FileStream(filePath, FileMode.Create));
                model.ImageUrl = uniqueFileName;
            }
            #endregion
            ModelState.Remove("ImageUrl");
            if (ModelState.IsValid)
            {
                AccommodationType newModel= new AccommodationType {Id= id, BasePrice = model.BasePrice, Description = model.Description, ImageUrl = model.ImageUrl, MaxCapacity = model.MaxCapacity, Name = model.Name };
                _typeService.Update(newModel);
                return RedirectToAction("Index");
            }
            return View(model);
        }
        [Authorize(Policy = "AdminOnly")]
        [HttpGet]
        public IActionResult AddType()
        {
            CreateAccommodationTypeViewModel model = new CreateAccommodationTypeViewModel();
            return View(model);
        }
        [Authorize(Policy = "AdminOnly")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AddType(CreateAccommodationTypeViewModel model, int id)
        {
            #region Img processing
            if (model.ImageFile != null)
            {
                var uniqueFileName = GetUniqueFileName(model.ImageFile.FileName);
                var uploads = Path.Combine(_hostingEnvironment.WebRootPath, "uploads");
                var filePath = Path.Combine(uploads, uniqueFileName);
                model.ImageFile.CopyTo(new FileStream(filePath, FileMode.Create));
                model.ImageUrl = uniqueFileName;
            }
            #endregion
            //ignore that imageUrl is empty try notmapped
            ModelState.Remove("ImageUrl");
            if (ModelState.IsValid)
            {
                AccommodationType newModel = new AccommodationType { Id = id, BasePrice = model.BasePrice, Description = model.Description, ImageUrl = model.ImageUrl, MaxCapacity = model.MaxCapacity, Name = model.Name };
                _typeService.Add(newModel);
                return RedirectToAction("Index");
            }
            return View(model);
        }
        private string GetUniqueFileName(string fileName)
        {
            fileName = Path.GetFileName(fileName);
            return Path.GetFileNameWithoutExtension(fileName)
                      + "_"
                      + Guid.NewGuid().ToString().Substring(0, 4)
                      + Path.GetExtension(fileName);
        }
    }
}
