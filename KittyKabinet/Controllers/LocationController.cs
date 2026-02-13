using Google.Protobuf.Reflection;
using KittyKabinet.Data;
using KittyKabinet.Models;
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

    public IActionResult UpdateLocation(int id)
    {
        var loca = _repo.GetKabinetLocation(id);
        if (loca == null)
        {
            return View("LocationNotFound");
        }
        return View(loca);
    }
    
    public IActionResult UpdateKabinet(KabinetLocation location)
    {
        _repo.UpdateLocation(location);

        return RedirectToAction("ViewLocation", new { id = location.KabinetNumber});
    }
    
    
}