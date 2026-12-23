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
            // 1. Si cambiamos de sesion o reiniciamos carrera (bajan las vueltas), limpiamos todo
            if (_lastProcessedLap != -1 && data.CompletedLaps < _lastProcessedLap)
            {
                _lastProcessedLap = -1;
                _fuelAtLastLap = -1;
                _fuelPerLapHistory.Clear();
                _lapTimeHistory.Clear();
                EstimatedRemainingLaps = 0;
                _twoLapsWarningGiven = false;
                _pitNowWarningGiven = false;
                _emergencyWarningGiven = false;
            }

            // Si la carrera ha terminado, no lanzamos mas avisos de combustible
            if (data.IsRaceFinished)
            {
                EstimatedRemainingLaps = 0;
                return null;
            }

            // 2. Actualizamos vueltas restantes en tiempo real (clave para carreras por tiempo)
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

            // 3. Si entramos a boxes, reseteamos los avisos para el siguiente stint
            if (data.InPitLane)
            {
                _twoLapsWarningGiven = false;
                _pitNowWarningGiven = false;
                _emergencyWarningGiven = false;
            }

            // 4. Aviso de emergencia en tiempo real (solo si ya tenemos historial fiable y no estamos en pit)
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

            // 5. Solo recalculamos el consumo cuando completamos una nueva vuelta
            if (data.CompletedLaps <= _lastProcessedLap)
                return null;

            // Medimos consumo solo si no venimos de boxes y avanzamos exactamente 1 vuelta
            if (_fuelAtLastLap > 0 && !data.InPitLane && data.CompletedLaps == _lastProcessedLap + 1)
            {
                double fuelUsed = _fuelAtLastLap - data.FuelLeft;

                // Descartamos valores irreales o saltos bruscos de carga de gasolina
                bool isReasonable = fuelUsed > 0.3 && fuelUsed < 10.0;
                if (isReasonable && _fuelPerLapHistory.Count > 0)
                {
                    double currentAvg = _fuelPerLapHistory.Average();
                    if (fuelUsed > currentAvg * 2.5)
                        isReasonable = false;
                }

                if (isReasonable)
                {
                    _fuelPerLapHistory.Add(fuelUsed);
                    if (_fuelPerLapHistory.Count > 5)
                        _fuelPerLapHistory.RemoveAt(0);
                }
            }

            if (data.LastLapTime > 10)
            {
                _lapTimeHistory.Add(data.LastLapTime);
                if (_lapTimeHistory.Count > 5)
                    _lapTimeHistory.RemoveAt(0);
            }

            _lastProcessedLap = data.CompletedLaps;
            _fuelAtLastLap = data.FuelLeft;

            if (_fuelPerLapHistory.Count == 0 || data.InPitLane)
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

            // Si llegamos con el margen de seguridad, no molestamos
            if (fuelToAdd <= 0)
                return null;

            // Aviso 1: Aviso previo (entre 2.0 y 3.3 vueltas restantes)
            if (lapsOfFuelLeft <= 3.3 && lapsOfFuelLeft > 2.0 && !_twoLapsWarningGiven)
            {
                _twoLapsWarningGiven = true;
                return $"En 2 vueltas entramos a repostar. Piensa en anadir {fuelToAdd} litros.";
            }

            // Aviso 2: Hay que entrar en esta vuelta (margen de 0.8 vueltas)
            if (lapsOfFuelLeft <= 2.0 && !_pitNowWarningGiven)
            {
                _pitNowWarningGiven = true;
                return $"Vas pa dentro, sin paquetes ni falacias. Entra ya y anade {fuelToAdd} litros.";
            }

            return null;
        }
    }
}