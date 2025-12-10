using DAL.Entities;
using DAL.Interfaces;
using DAL.Services;
using HouseBooking.MVC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace HouseBooking.MVC.Controllers
{
    //Only for admin
    [Authorize(Policy = "AdminOnly")]
    public class AccommodationController : Controller
    {
        private IAccommodationService _accService;
		private IAccommodationTypeService _typeService;
		public AccommodationController(IAccommodationService accService, IAccommodationTypeService typeService)
        {
            _accService = accService;
            _typeService = typeService;
        }
        public IActionResult Index()
        {
            AccommodationViewModel list = new AccommodationViewModel();
            list.DetailsAccommodationViewModels = _accService.GetAll()
				.Select(a => new DetailsAccommodationViewModel { Id = a.Id, AccommodationNumber = a.AccommodationNumber, AccommodationTypeId = a.AccommodationTypeId , AccommodationTypeViewModel = new AccommodationTypeViewModel(a.AccommodationType)}).ToList();
            list.Types = FillTypesListItems();
			return View(list);
        }
        public IActionResult Details(int id)
        {
            DetailsAccommodationViewModel model = new DetailsAccommodationViewModel(_accService.GetById(id));
            return View(model);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AddAccommodation(AccommodationViewModel model, int id)
        {
            ModelState.Remove("Types");
            ModelState.Remove("DetailsAccommodationViewModels");
            if (ModelState.IsValid)
            {
                Accommodation newModel = new Accommodation { Id = id, AccommodationNumber = model.AccommodationNumber, AccommodationTypeId = model.SelectedTypeId };
                _accService.Add(newModel);
                return RedirectToAction("Index");
            }
            return RedirectToAction("Index",model);
        }
        [HttpDelete]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            _accService.DeleteById(id);
            return RedirectToAction("Index");
        }
        private List<SelectListItem> FillTypesListItems()
        {
			return _typeService.GetAll().Select(x => new SelectListItem(x.Name, x.Id.ToString())).ToList();
		}
	}
}
