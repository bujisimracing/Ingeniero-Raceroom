using RaceRoomEngineer.Models;

namespace RaceRoomEngineer.Logic
{
    public class PitLimiterMonitor
    {
        private bool _warnedInThisPit;

        public string? ProcessTelemetry(TelemetryData data)
        {
            if (!data.InPitLane)
            {
                _warnedInThisPit = false;
                return null;
            }

            if (_warnedInThisPit)
                return null;

            // Si estamos en el pit lane sin limitador y rodando rápido
            if (!data.PitLimiterOn && data.CarSpeedKmh > 65)
            {
                _warnedInThisPit = true;
                return "¡Frena y activa el limitador!";
            }

            return null;
        }
    }
}