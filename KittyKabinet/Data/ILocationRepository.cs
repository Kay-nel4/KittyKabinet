using Dapper;
using System.Data;
using KittyKabinet.Models;

namespace KittyKabinet.Data;

public interface ILocationRepository
{
    public IEnumerable<KabinetLocation> GetAllLocations();
    public KabinetLocation GetKabinetLocation(int id);
    
    void UpdateLocation(KabinetLocation location);
}