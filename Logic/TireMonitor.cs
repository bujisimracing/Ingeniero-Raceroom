using RaceRoomEngineer.Models;

namespace RaceRoomEngineer.Logic
{
    public class TireMonitor
    {
        private readonly double _cliffThreshold;
        private bool _flWarned, _frWarned, _rlWarned, _rrWarned;

        public TireMonitor(double cliffThreshold = 0.35)
        {
            _cliffThreshold = cliffThreshold;
        }

        public string? ProcessTelemetry(TelemetryData data)
        {
            if (data.InPitLane)
            {
                // Si entramos a boxes, reseteamos avisos por si cambiamos gomas
                _flWarned = _frWarned = _rlWarned = _rrWarned = false;
                return null;
            }

            if (data.TireWearFL <= _cliffThreshold && !_flWarned)
            {
                _flWarned = true;
                return "Neumático delantero izquierdo muy gastado";
            }
            if (data.TireWearFR <= _cliffThreshold && !_frWarned)
            {
                _frWarned = true;
                return "Neumático delantero derecho muy gastado";
            }
            if (data.TireWearRL <= _cliffThreshold && !_rlWarned)
            {
                _rlWarned = true;
                return "Neumático trasero izquierdo muy gastado";
            }
            if (data.TireWearRR <= _cliffThreshold && !_rrWarned)
            {
                _rrWarned = true;
                return "Neumático trasero derecho muy gastado.";
            }

            return null;
        }
    }
}