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
        public int TrackSector { get; set; }
        public bool IsRaceFinished { get; set; }

        public double TireWearFL { get; set; }
        public double TireWearFR { get; set; }
        public double TireWearRL { get; set; }
        public double TireWearRR { get; set; }

        public bool CarLeft { get; set; }
        public bool CarRight { get; set; }

        public double CarAheadLastLap { get; set; }
        public double CarBehindLastLap { get; set; }

        public double CarSpeedKmh { get; set; }
        public bool PitLimiterOn { get; set; }
        public double PitSpeedLimitKmh { get; set; }

        public double AeroDamage { get; set; } = 1.0;
        public double EngineDamage { get; set; } = 1.0;
        public double TransmissionDamage { get; set; } = 1.0;
        public double SuspensionDamage { get; set; } = 1.0;
    }
}