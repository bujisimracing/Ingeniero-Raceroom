using RaceRoomEngineer.Models;

namespace RaceRoomEngineer.Logic
{
    public class PaceTracker
    {
        private TelemetryData? _latestData;

        public void UpdateTelemetry(TelemetryData data)
        {
            _latestData = data;
        }

        public string GetPaceReport()
        {
            if (_latestData == null || _latestData.LastLapTime <= 10)
                return "Aun no tengo datos suficientes de ritmo.";

            var messages = new List<string>();

            if (_latestData.CarAheadLastLap > 10)
            {
                double diffAhead = _latestData.CarAheadLastLap - _latestData.LastLapTime;
                if (Math.Abs(diffAhead) < 0.05)
                    messages.Add("Vas clavando el ritmo con el de delante.");
                else
                {
                    string statusAhead = diffAhead > 0 ? "mas lento" : "mas rapido";
                    messages.Add($"Delante va {Math.Abs(diffAhead):F1} segundos {statusAhead} que tu.");
                }
            }

            if (_latestData.CarBehindLastLap > 10)
            {
                double diffBehind = _latestData.CarBehindLastLap - _latestData.LastLapTime;
                if (Math.Abs(diffBehind) < 0.05)
                    messages.Add("Con el de detras vas igualado.");
                else
                {
                    string statusBehind = diffBehind > 0 ? "mas lento" : "mas rapido";
                    messages.Add($"Detras va {Math.Abs(diffBehind):F1} segundos {statusBehind} que tu.");
                }
            }

            if (messages.Count == 0)
                return "No hay datos de vuelta de los coches cercanos.";

            return string.Join(" ", messages);
        }
    }
}