using CityBreaks.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace CityBreaks.Web.Controllers
{
    public class CityController : Controller
    {
        private readonly ICityService _cityService;

        public CityController(ICityService cityService)
        {
            _cityService = cityService;
        }

        public async Task<IActionResult> Index()
        {
            var cities = await _cityService.GetAllAsync();
            return View(cities);
        }
        [Route("City/{name}")]
        public async Task<IActionResult> CityDetails(string name)
        {
            var city = await _cityService.GetByNameAsync(name);
            if (city == null) return NotFound();

            return View("CityDetails", city);
        }
    }
}
