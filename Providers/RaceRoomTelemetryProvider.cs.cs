using System.IO.MemoryMappedFiles;
using System.Runtime.InteropServices;
using RaceRoomEngineer.Models;
using R3E.Data;

namespace RaceRoomEngineer.Providers
{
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

            // Si RaceRoom no está abierto o no hay sesión activa, devolvemos un estado vacío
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
                // RaceRoom aún no está abierto; seguiremos intentando en silencio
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
            return new TelemetryData
            {
                CompletedLaps = r3e.CompletedLaps,
                TotalLaps = r3e.NumberOfLaps > 0 ? r3e.NumberOfLaps : 0,
                SessionTimeRemaining = r3e.SessionTimeRemaining,
                FuelLeft = r3e.FuelLeft,
                FuelCapacity = r3e.FuelCapacity,
                LastLapTime = r3e.LapTimePreviousSelf,
                InPitLane = r3e.InPitlane == 1,

                // Desgaste de neumáticos (1.0 = nuevo, 0.0 = destrozado)
                TireWearFL = r3e.TireWear.FrontLeft,
                TireWearFR = r3e.TireWear.FrontRight,
                TireWearRL = r3e.TireWear.RearLeft,
                TireWearRR = r3e.TireWear.RearRight,

                // Limitador y velocidad en boxes
                CarSpeedKmh = r3e.CarSpeed * 3.6,
                PitLimiterOn = r3e.PitLimiter == 1,
                PitSpeedLimitKmh = r3e.SessionPitSpeedLimit * 3.6,

                // Daños del coche (1.0 = perfecto, 0.0 = destrozado)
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