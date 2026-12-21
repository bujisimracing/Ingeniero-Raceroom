using RaceRoomEngineer.Models;

namespace RaceRoomEngineer.Providers
{
    public interface ITelemetryProvider
    {
        TelemetryData GetLatestData();
    }
}