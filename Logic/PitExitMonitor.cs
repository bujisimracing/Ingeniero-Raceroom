using RaceRoomEngineer.Models;

namespace RaceRoomEngineer.Logic
{
    public class PitExitMonitor
    {
        private bool _wasInPitLane = false;

        // "Foto" de cómo entramos a boxes
        private double _entryTireFL, _entryTireFR, _entryTireRL, _entryTireRR;
        private double _entryAero, _entryEngine, _entryTrans, _entrySusp;

        public string? ProcessTelemetry(TelemetryData data, double avgFuelPerLap)
        {
            // 1. Acabamos de ENTRAR en boxes -> guardamos estado de entrada
            if (data.InPitLane && !_wasInPitLane)
            {
                _entryTireFL = data.TireWearFL;
                _entryTireFR = data.TireWearFR;
                _entryTireRL = data.TireWearRL;
                _entryTireRR = data.TireWearRR;

                _entryAero = data.AeroDamage;
                _entryEngine = data.EngineDamage;
                _entryTrans = data.TransmissionDamage;
                _entrySusp = data.SuspensionDamage;
            }

            // 2. Acabamos de SALIR de boxes -> comparamos y damos el parte
            string? message = null;
            if (!data.InPitLane && _wasInPitLane)
            {
                var parts = new List<string>();

                // Combustible y vueltas estimadas
                string fuelMsg = $"Salimos con {Math.Round(data.FuelLeft, 1)} litros";
                if (avgFuelPerLap > 0.1)
                {
                    int lapsLeft = (int)Math.Floor(data.FuelLeft / avgFuelPerLap);
                    fuelMsg += $" para unas {lapsLeft} vueltas";
                }
                parts.Add(fuelMsg);

                // Neumáticos cambiados (solo decimos algo si se ha cambiado al menos 1)
                int tiresChanged = 0;
                if (data.TireWearFL > _entryTireFL + 0.05) tiresChanged++;
                if (data.TireWearFR > _entryTireFR + 0.05) tiresChanged++;
                if (data.TireWearRL > _entryTireRL + 0.05) tiresChanged++;
                if (data.TireWearRR > _entryTireRR + 0.05) tiresChanged++;

                if (tiresChanged == 4)
                    parts.Add("hemos cambiado los 4 neumáticos");
                else if (tiresChanged > 0)
                    parts.Add($"hemos cambiado {tiresChanged} neumáticos");

                // Reparaciones
                bool repaired =
                    data.AeroDamage > _entryAero + 0.02 ||
                    data.EngineDamage > _entryEngine + 0.02 ||
                    data.TransmissionDamage > _entryTrans + 0.02 ||
                    data.SuspensionDamage > _entrySusp + 0.02;

                if (repaired)
                {
                    parts.Add($"coche reparado. {GetDamageReport(data)}");
                }

                message = string.Join(", ", parts) + ".";
            }

            _wasInPitLane = data.InPitLane;
            return message;
        }

        // Método para consultar el estado de los daños cuando tengas un toque
        public string GetDamageReport(TelemetryData data)
        {
            var issues = new List<string>();

            if (data.AeroDamage < 0.99)
                issues.Add($"aerodinámica al {Math.Round(data.AeroDamage * 100)} por ciento");
            if (data.EngineDamage < 0.99)
                issues.Add($"motor al {Math.Round(data.EngineDamage * 100)} por ciento");
            if (data.TransmissionDamage < 0.99)
                issues.Add($"transmisión al {Math.Round(data.TransmissionDamage * 100)} por ciento");
            if (data.SuspensionDamage < 0.99)
                issues.Add($"suspensión al {Math.Round(data.SuspensionDamage * 100)} por ciento");

            if (issues.Count == 0)
                return "No hay daños, seguimos";

            return "estado actual: " + string.Join(", ", issues);
        }
    }
}