using RaceRoomEngineer.Models;

namespace RaceRoomEngineer.Logic
{
    public class FuelCalculator
    {
        private const double SafetyMarginLaps = 0.8;

        private int _lastProcessedLap = -1;
        private double _fuelAtLastLap = -1;
        public double AverageFuelPerLap => _fuelPerLapHistory.Count > 0 ? _fuelPerLapHistory.Average() : 0;
        public int EstimatedRemainingLaps { get; private set; } = 0;

        private readonly List<double> _fuelPerLapHistory = new();
        private readonly List<double> _lapTimeHistory = new();

        private bool _twoLapsWarningGiven = false;
        private bool _pitNowWarningGiven = false;
        private bool _emergencyWarningGiven = false;

        public string? ProcessTelemetry(TelemetryData data)
        {
            // Actualizamos el estimado de vueltas restantes en tiempo real
            if (data.TotalLaps > 0)
            {
                EstimatedRemainingLaps = Math.Max(0, data.TotalLaps - data.CompletedLaps);
            }
            else if (data.SessionTimeRemaining > 0)
            {
                double refLapTime = _lapTimeHistory.Count > 0
                    ? _lapTimeHistory.Average()
                    : (data.LastLapTime > 10 ? data.LastLapTime : 0);

                if (refLapTime > 10)
                {
                    EstimatedRemainingLaps = (int)Math.Ceiling(data.SessionTimeRemaining / refLapTime) + 1;
                }
            }

            // Si entramos a boxes, reseteamos los avisos para el siguiente stint
            if (data.InPitLane)
            {
                _twoLapsWarningGiven = false;
                _pitNowWarningGiven = false;
                _emergencyWarningGiven = false;
            }

            // Aviso de emergencia en tiempo real (en mitad de vuelta) si bajamos del margen seguro
            if (_fuelPerLapHistory.Count > 0 && !data.InPitLane && !_emergencyWarningGiven)
            {
                double currentAvgFuel = _fuelPerLapHistory.Average();
                double currentLapsLeft = data.FuelLeft / currentAvgFuel;
                if (currentLapsLeft <= 1.2 && EstimatedRemainingLaps > 1)
                {
                    _emergencyWarningGiven = true;
                    return "Atencion, combustible critico. Entra a boxes en esta vuelta o no llegas.";
                }
            }

            // Solo recalculamos el consumo cuando completamos una nueva vuelta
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

            EstimatedRemainingLaps = (int)Math.Max(0, lapsRemaining);

            double lapsOfFuelLeft = data.FuelLeft / avgFuelPerLap;
            double fuelNeededTotal = (lapsRemaining + SafetyMarginLaps) * avgFuelPerLap;
            double fuelToAdd = Math.Ceiling(fuelNeededTotal - data.FuelLeft);

            // Resumen silencioso en consola
            Console.WriteLine($"Vuelta {data.CompletedLaps} | Consumo: {avgFuelPerLap:F2}L | Quedan: {data.FuelLeft:F1}L ({lapsOfFuelLeft:F1} vtas) | Faltan: {lapsRemaining} vtas | Anadir (+{SafetyMarginLaps} vta): {Math.Max(0, fuelToAdd)}L");

            // Si nos llega con el margen de 0.8 vueltas para terminar, no molestamos
            if (fuelToAdd <= 0)
                return null;

            // Aviso 1: Aviso previo (entre 2.0 y 3.3 vueltas restantes)
            if (lapsOfFuelLeft <= 3.3 && lapsOfFuelLeft > 2.0 && !_twoLapsWarningGiven)
            {
                _twoLapsWarningGiven = true;
                return $"En 2 vueltas entramos a repostar. Piensa en anadir {fuelToAdd} litros.";
            }

            // Aviso 2: Hay que entrar en esta vuelta (con margen de 0.8 vueltas en la recamara)
            if (lapsOfFuelLeft <= 2.0 && !_pitNowWarningGiven)
            {
                _pitNowWarningGiven = true;
                return $"Vas pa dentro, sin paquetes ni falacias. Entra ya y anade {fuelToAdd} litros.";
            }

            return null;
        }
    }
}