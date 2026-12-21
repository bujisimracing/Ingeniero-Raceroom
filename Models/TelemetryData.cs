namespace RaceRoomEngineer.Models
{
    public class TelemetryData
    {
        public int CompletedLaps { get; set; }
        public int TotalLaps { get; set; }
        public double SessionTimeRemaining { get; set; }
        public double FuelLeft { get; set; }
        public double FuelCapacity { get; set; }
        public double LastLapTime { get; set; }
        public bool InPitLane { get; set; }

        // Desgaste de neumáticos (1.0 = nuevo, 0.0 = destrozado)
        public double TireWearFL { get; set; }
        public double TireWearFR { get; set; }
        public double TireWearRL { get; set; }
        public double TireWearRR { get; set; }

        // Spotter / Radar (true si hay un coche solapado a ese lado)
        public bool CarLeft { get; set; }
        public bool CarRight { get; set; }

        // Ritmo de rivales (en segundos; 0 si no hay coche)
        public double CarAheadLastLap { get; set; }
        public double CarBehindLastLap { get; set; }

        // Limitador y velocidad en boxes
        public double CarSpeedKmh { get; set; }
        public bool PitLimiterOn { get; set; }
        public double PitSpeedLimitKmh { get; set; }

        // Daños del coche (1.0 = perfecto, 0.0 = destrozado)
        public double AeroDamage { get; set; } = 1.0;
        public double EngineDamage { get; set; } = 1.0;
        public double TransmissionDamage { get; set; } = 1.0;
        public double SuspensionDamage { get; set; } = 1.0;
    }
}