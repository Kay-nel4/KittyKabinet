using System.Data;
using Dapper;
using KittyKabinet.Models;

namespace KittyKabinet.Data;

public class LocationRepository : ILocationRepository
{
    private readonly IDbConnection _connection;

    public LocationRepository(IDbConnection connection)
    {
        _connection = connection;
    }
    public IEnumerable<KabinetLocation> GetAllLocations()
    {
        return _connection.Query<KabinetLocation>("SELECT * FROM catfood");
    }

    public KabinetLocation GetKabinetLocation(int id)
    {
        return _connection.QuerySingle<KabinetLocation>("SELECT * FROM catfood WHERE KabinetNumber = @id;", new {id});
    }

    public void UpdateLocation(KabinetLocation location)
    {
        _connection.Execute("UPDATE catfood SET Dryfood = @dryfood, CannedFood = @cans, Treats = @treats WHERE KabinetNumber = @id;",
            new {dryfood = location.DryFood, cans =  location.CannedFood, treats = location.Treats, id = location.KabinetNumber});
    }
}