using RaceRoomEngineer.Models;

namespace RaceRoomEngineer.Logic
{
    public class FuelCalculator
    {
        private int _lastProcessedLap = -1;
        private double _fuelAtLastLap = -1;
        public double AverageFuelPerLap => _fuelPerLapHistory.Count > 0 ? _fuelPerLapHistory.Average() : 0;
        private readonly List<double> _fuelPerLapHistory = new();
        private readonly List<double> _lapTimeHistory = new();

        private bool _twoLapsWarningGiven = false;
        private bool _pitNowWarningGiven = false;

        public string? ProcessTelemetry(TelemetryData data)
        {
            // Si entramos a boxes, reseteamos los avisos para el siguiente stint
            if (data.InPitLane)
            {
                _twoLapsWarningGiven = false;
                _pitNowWarningGiven = false;
            }

            // Solo recalculamos cuando completamos una nueva vuelta
            if (data.CompletedLaps <= _lastProcessedLap)
                return null;

            if (_fuelAtLastLap > 0 && !data.InPitLane)
            {
                double fuelUsed = _fuelAtLastLap - data.FuelLeft;
                if (fuelUsed > 0.1 && fuelUsed < 20)
                {
                    _fuelPerLapHistory.Add(fuelUsed);
                    if (_fuelPerLapHistory.Count > 5) _fuelPerLapHistory.RemoveAt(0);
                }
            }

            if (data.LastLapTime > 10)
            {
                _lapTimeHistory.Add(data.LastLapTime);
                if (_lapTimeHistory.Count > 5) _lapTimeHistory.RemoveAt(0);
            }

            _lastProcessedLap = data.CompletedLaps;
            _fuelAtLastLap = data.FuelLeft;

            if (_fuelPerLapHistory.Count == 0)
                return null;

            double avgFuelPerLap = _fuelPerLapHistory.Average();
            double avgLapTime = _lapTimeHistory.Count > 0 ? _lapTimeHistory.Average() : 90;

            double lapsRemaining = data.TotalLaps > 0
                ? data.TotalLaps - data.CompletedLaps
                : Math.Ceiling(data.SessionTimeRemaining / avgLapTime) + 1;

            double lapsOfFuelLeft = data.FuelLeft / avgFuelPerLap;
            double fuelNeededTotal = lapsRemaining * avgFuelPerLap;
            double fuelToAdd = Math.Ceiling(fuelNeededTotal - data.FuelLeft);

            // Resumen silencioso en consola
            Console.WriteLine($"Vuelta {data.CompletedLaps} | Consumo: {avgFuelPerLap:F2}L | Quedan: {data.FuelLeft:F1}L ({lapsOfFuelLeft:F1} vtas) | Faltan: {lapsRemaining} vtas | Añadir: {Math.Max(0, fuelToAdd)}L");

            // Si nos llega para terminar la carrera, no molestamos
            if (fuelToAdd <= 0)
                return null;

            // Aviso 1: Quedan 2 vueltas (o menos) para entrar, pero todavía no es esta
            if (lapsOfFuelLeft <= 3.0 && lapsOfFuelLeft > 1.5 && !_twoLapsWarningGiven)
            {
                _twoLapsWarningGiven = true;
                return $"En 2 vueltas entramos a repostar. Piensa en añadir {fuelToAdd} litros.";
            }

            // Aviso 2: Hay que entrar en esta misma vuelta
            if (lapsOfFuelLeft <= 1.5 && !_pitNowWarningGiven)
            {
                _pitNowWarningGiven = true;
                return $"Vas pa dentro, sin paquetes ni falacias. Entra ya y añade {fuelToAdd} litros.";
            }

            return null;
        }
    }
}