using System.IO.MemoryMappedFiles;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using RaceRoomEngineer.Models;
using R3E.Data;

namespace RaceRoomEngineer.Providers
{
    [SupportedOSPlatform("windows")]
    public class RaceRoomTelemetryProvider : ITelemetryProvider, IDisposable
    {
        private const string MappedFileName = "$R3E";
        private MemoryMappedFile? _mappedFile;
        private MemoryMappedViewAccessor? _accessor;
        private bool _connected;

        public TelemetryData GetLatestData()
        {
            if (!_connected)
            {
                TryConnect();
            }

            if (_connected && _accessor != null)
            {
                try
                {
                    int size = Marshal.SizeOf<Shared>();
                    byte[] buffer = new byte[size];
                    _accessor.ReadArray(0, buffer, 0, size);

                    var handle = GCHandle.Alloc(buffer, GCHandleType.Pinned);
                    Shared r3eData;
                    try
                    {
                        r3eData = Marshal.PtrToStructure<Shared>(handle.AddrOfPinnedObject());
                    }
                    finally
                    {
                        handle.Free();
                    }

                    return MapToTelemetryData(r3eData);
                }
                catch
                {
                    Disconnect();
                }
            }

            return new TelemetryData();
        }

        private void TryConnect()
        {
            try
            {
                _mappedFile = MemoryMappedFile.OpenExisting(MappedFileName, MemoryMappedFileRights.Read);
                _accessor = _mappedFile.CreateViewAccessor(0, 0, MemoryMappedFileAccess.Read);
                _connected = true;
                Console.WriteLine("[R3E]: Conectado a la memoria compartida de RaceRoom.");
            }
            catch (FileNotFoundException)
            {
                _connected = false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[R3E AVISO]: No se pudo abrir memoria compartida ({ex.Message}).");
                _connected = false;
            }
        }

        private void Disconnect()
        {
            _accessor?.Dispose();
            _mappedFile?.Dispose();
            _accessor = null;
            _mappedFile = null;
            _connected = false;
        }

        private static TelemetryData MapToTelemetryData(Shared r3e)
        {
            double carAheadLastLap = 0;
            double carBehindLastLap = 0;

            if (r3e.DriverData != null && r3e.Position > 0 && r3e.NumCars > 1)
            {
                int count = Math.Min(r3e.NumCars, r3e.DriverData.Length);
                for (int i = 0; i < count; i++)
                {
                    var driver = r3e.DriverData[i];
                    if (driver.Place == r3e.Position - 1)
                    {
                        carAheadLastLap = driver.SectorTimePreviousSelf.Sector3;
                    }
                    else if (driver.Place == r3e.Position + 1)
                    {
                        carBehindLastLap = driver.SectorTimePreviousSelf.Sector3;
                    }
                }
            }

            return new TelemetryData
            {
                CompletedLaps = r3e.CompletedLaps,
                TotalLaps = r3e.NumberOfLaps > 0 ? r3e.NumberOfLaps : 0,
                SessionTimeRemaining = r3e.SessionTimeRemaining,
                FuelLeft = r3e.FuelLeft,
                FuelCapacity = r3e.FuelCapacity,
                LastLapTime = r3e.LapTimePreviousSelf,
                InPitLane = r3e.InPitlane == 1,
                TrackSector = r3e.TrackSector,
                IsRaceFinished = r3e.Flags.Checkered == 1
                    || (r3e.NumberOfLaps > 0 && r3e.CompletedLaps >= r3e.NumberOfLaps)
                    || (r3e.NumberOfLaps <= 0 && r3e.SessionTimeRemaining <= 0 && r3e.CompletedLaps > 0),

                TireWearFL = r3e.TireWear.FrontLeft,
                TireWearFR = r3e.TireWear.FrontRight,
                TireWearRL = r3e.TireWear.RearLeft,
                TireWearRR = r3e.TireWear.RearRight,

                CarAheadLastLap = carAheadLastLap,
                CarBehindLastLap = carBehindLastLap,

                CarSpeedKmh = r3e.CarSpeed * 3.6,
                PitLimiterOn = r3e.PitLimiter == 1,
                PitSpeedLimitKmh = r3e.SessionPitSpeedLimit * 3.6,

                AeroDamage = r3e.CarDamage.Aerodynamics,
                EngineDamage = r3e.CarDamage.Engine,
                TransmissionDamage = r3e.CarDamage.Transmission,
                SuspensionDamage = r3e.CarDamage.Suspension
            };
        }

        public void Dispose()
        {
            Disconnect();
        }
    }
}