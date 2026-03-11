using Microsoft.AspNetCore.Mvc;
using ObiletCase.Services;

namespace ObiletCase.Controllers
{
    public class HomeController : Controller
    {
        private readonly ObiletApiService _obiletApiService;

        public HomeController(ObiletApiService obiletApiService)
        {
            _obiletApiService = obiletApiService;
        }

        public async Task<IActionResult> Index()
        {
            var session = await _obiletApiService.GetSessionAsync();

            if (session == null)
                return Content("Session alınamadı");

            var locations = await _obiletApiService.GetBusLocationsAsync(session);

            ViewBag.Locations = locations;

            ViewBag.DefaultDate = DateTime.Today.AddDays(1).ToString("yyyy-MM-dd");

            return View();
        }

        public async Task<IActionResult> Privacy()
        {
            return View();
        }

        public async Task<IActionResult> TestSession()
        {
            try
            {
                var session = await _obiletApiService.GetSessionAsync();

                if (session == null)
                {
                    return Content("Session null.");
                }

                return Content($"SessionId: {session.SessionId} - DeviceId: {session.DeviceId}");
            }
            catch (Exception ex)
            {
                return Content($"Hata: {ex.Message}");
            }
        }

        public async Task<IActionResult> Locations()
        {
            try
            {
                var session = await _obiletApiService.GetSessionAsync();

                if (session == null)
                {
                    return Content("Session null.");
                }

                var locations = await _obiletApiService.GetBusLocationsAsync(session);

                return Json(locations);
            }
            catch (Exception ex)
            {
                return Content($"Hata: {ex.Message}");
            }
        }

        [HttpPost]
        public async Task<IActionResult> Search(int? originId, int? destinationId, DateTime? departureDate)
        {
            if (!originId.HasValue || !destinationId.HasValue || !departureDate.HasValue)
            {
                TempData["Error"] = "Lütfen tüm alanları doldurun.";
                return RedirectToAction("Index");
            }

            var session = await _obiletApiService.GetSessionAsync();

            if (session == null)
            {
                TempData["Error"] = "Session null.";
                return RedirectToAction("Index");
            }

            var journeys = await _obiletApiService.GetJourneysAsync(
                session,
                originId.Value,
                destinationId.Value,
                departureDate.Value);

            ViewBag.OriginId = originId.Value;
            ViewBag.DestinationId = destinationId.Value;
            ViewBag.DepartureDate = departureDate.Value.ToString("dd.MM.yyyy");

            return View("Journeys", journeys);
        }
    }
}