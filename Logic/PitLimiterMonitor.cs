using RaceRoomEngineer.Models;

namespace RaceRoomEngineer.Logic
{
    public class PitLimiterMonitor
    {
        private bool _warnedInThisPit;
        private bool _warnedInSector3;

        public string? ProcessTelemetry(TelemetryData data, bool shouldPitThisLap = false)
        {
            if (data.TrackSector == 1)
            {
                _warnedInSector3 = false;
            }

            if (shouldPitThisLap && data.TrackSector == 3 && !data.InPitLane && !_warnedInSector3)
            {
                _warnedInSector3 = true;
                return "Ultimo sector, atento a la entrada de boxes y al limitador.";
            }

            if (!data.InPitLane)
            {
                _warnedInThisPit = false;
                return null;
            }

            if (_warnedInThisPit)
                return null;

            if (!data.PitLimiterOn && data.CarSpeedKmh > 62)
            {
                _warnedInThisPit = true;
                return "Atento al pit, frena y activa el limitador.";
            }

            return null;
        }
    }
}