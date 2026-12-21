using RaceRoomEngineer.Models;

namespace RaceRoomEngineer.Providers
{
    public class SimulatedTelemetryProvider : ITelemetryProvider
    {
        private int _laps = 0;
        private double _fuel = 30.0;
        private double _timeRemaining = 3600;
        private DateTime _lastLapTimestamp = DateTime.Now;
        private bool _repairedAndRefueled = false;

        public TelemetryData GetLatestData()
        {
            if ((DateTime.Now - _lastLapTimestamp).TotalSeconds >= 5)
            {
                _laps++;
                _fuel -= 3.1;
                _timeRemaining -= 95;
                _lastLapTimestamp = DateTime.Now;

                if (_fuel < 0) _fuel = 0;
            }

            bool inPit = _laps == 5;

            // Simulamos que al salir de boxes en la vuelta 6 hemos repostado
            if (_laps == 6 && !_repairedAndRefueled)
            {
                _fuel = 45.0;
                _repairedAndRefueled = true;
            }

            return new TelemetryData
            {
                CompletedLaps = _laps,
                TotalLaps = 20,
                SessionTimeRemaining = _timeRemaining,
                FuelLeft = Math.Round(_fuel, 2),
                FuelCapacity = 100.0,
                LastLapTime = 95.2,
                InPitLane = inPit,

                // Antes de la parada se desgastan; en la vuelta 6 cambiamos solo los delanteros
                TireWearFL = _laps >= 6 ? 1.0 : Math.Max(0, 1.0 - (_laps * 0.08)),
                TireWearFR = _laps >= 6 ? 1.0 : Math.Max(0, 1.0 - (_laps * 0.08)),
                TireWearRL = Math.Max(0, 1.0 - (_laps * 0.04)),
                TireWearRR = Math.Max(0, 1.0 - (_laps * 0.04)),

                CarLeft = _laps == 2,
                CarRight = _laps == 4,
                CarAheadLastLap = 94.8,
                CarBehindLastLap = 95.9,

                CarSpeedKmh = inPit ? 90.0 : 210.0,
                PitLimiterOn = false,
                PitSpeedLimitKmh = 60.0,

                // Simulamos un toque en la vuelta 4 (aero al 70%), que se repara al salir en la 6
                AeroDamage = (_laps >= 4 && _laps <= 5) ? 0.70 : 1.0,
                EngineDamage = 1.0,
                TransmissionDamage = 1.0,
                SuspensionDamage = 1.0
            };
        }
    }
}