using KittyKabinet.Data;
using Microsoft.AspNetCore.Mvc;

namespace KittyKabinet.Controllers;

public class LocationController : Controller
{
    private readonly ILocationRepository _repo;

    public LocationController(ILocationRepository repo)
    {
        _repo = repo;
    }
    // GET
    public IActionResult Index()
    {
        var catfood = _repo.GetAllLocations();
        return View(catfood);
    }

    public IActionResult ViewLocation(int id)
    {
        var kabinet = _repo.GetKabinetLocation(id);
        return View(kabinet);
    }
    
    
}