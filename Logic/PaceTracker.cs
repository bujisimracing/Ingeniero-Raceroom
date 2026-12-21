using RaceRoomEngineer.Models;

namespace RaceRoomEngineer.Logic
{
    public class PaceTracker
    {
        private TelemetryData? _latestData;

        // Se sigue llamando en el bucle principal solo para tener los datos actualizados
        public void UpdateTelemetry(TelemetryData data)
        {
            _latestData = data;
        }

        // Este método solo habla cuando tú se lo pides
        public string GetPaceReport()
        {
            if (_latestData == null || _latestData.LastLapTime <= 10)
                return "Aún no tengo datos suficientes de ritmo.";

            var messages = new List<string>();

            // Coche de delante
            if (_latestData.CarAheadLastLap > 10)
            {
                double diffAhead = _latestData.CarAheadLastLap - _latestData.LastLapTime;
                if (Math.Abs(diffAhead) < 0.05)
                    messages.Add("Vas clavando el ritmo con el de delante.");
                else
                {
                    string statusAhead = diffAhead > 0 ? "más lento" : "más rápido";
                    messages.Add($"Delante va {Math.Abs(diffAhead):F1} segundos {statusAhead} que tú.");
                }
            }

            // Coche de detrás
            if (_latestData.CarBehindLastLap > 10)
            {
                double diffBehind = _latestData.CarBehindLastLap - _latestData.LastLapTime;
                if (Math.Abs(diffBehind) < 0.05)
                    messages.Add("Con el de detrás vas igualado.");
                else
                {
                    string statusBehind = diffBehind > 0 ? "más lento" : "más rápido";
                    messages.Add($"Detrás va {Math.Abs(diffBehind):F1} segundos {statusBehind} que tú.");
                }
            }

            if (messages.Count == 0)
                return "No hay datos de los coches cercanos.";

            return string.Join(" ", messages);
        }
    }
}