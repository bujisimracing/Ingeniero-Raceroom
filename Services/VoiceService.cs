using System.Collections.Concurrent;
using System.Diagnostics;
using System.Media;
using System.Text;

namespace RaceRoomEngineer.Services
{
    public class VoiceService
    {
        private readonly string _piperExePath;
        private readonly string _modelPath;
        private readonly ConcurrentQueue<string> _speechQueue = new();
        private readonly AutoResetEvent _queueSignal = new(false);

        public VoiceService(string modelFileName = "es_ES-davefx-medium.onnx")
        {
            string baseDir = AppContext.BaseDirectory;
            string piperDir = Path.Combine(baseDir, "piper");

            // Si estamos ejecutando con 'dotnet run', buscamos también en la carpeta del proyecto
            if (!Directory.Exists(piperDir))
            {
                piperDir = Path.Combine(Directory.GetCurrentDirectory(), "piper");
            }

            _piperExePath = Path.Combine(piperDir, "piper.exe");
            _modelPath = Path.Combine(piperDir, modelFileName);

            if (!File.Exists(_piperExePath) || !File.Exists(_modelPath))
            {
                Console.WriteLine($"[VOZ] AVISO: No se encontró Piper o el modelo en: {piperDir}");
                Console.WriteLine("[VOZ] Asegúrate de tener piper.exe y los archivos .onnx / .onnx.json en la carpeta 'piper'.");
            }

            // Hilo en segundo plano que va leyendo la cola de frases en orden
            Task.Run(ProcessQueue);
        }

        public void Speak(string message)
        {
            if (string.IsNullOrWhiteSpace(message)) return;

            Console.WriteLine($"[RADIO]: {message}");
            _speechQueue.Enqueue(message);
            _queueSignal.Set();
        }

        private void ProcessQueue()
        {
            while (true)
            {
                if (_speechQueue.TryDequeue(out var text))
                {
                    SpeakWithPiper(text);
                }
                else
                {
                    _queueSignal.WaitOne(100);
                }
            }
        }

        private void SpeakWithPiper(string text)
        {
            if (!File.Exists(_piperExePath) || !File.Exists(_modelPath))
                return;

            string tempWav = Path.Combine(Path.GetTempPath(), $"r3e_tts_{Guid.NewGuid():N}.wav");

            try
            {
                var psi = new ProcessStartInfo
                {
                    FileName = _piperExePath,
                    Arguments = $"--model \"{_modelPath}\" --output_file \"{tempWav}\"",
                    RedirectStandardInput = true,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    StandardInputEncoding = new UTF8Encoding(false),
                    UseShellExecute = false,
                    CreateNoWindow = true
                };

                using var process = Process.Start(psi);
                if (process == null) return;

                // Pasamos el texto a Piper en UTF-8 sin BOM y cerramos la entrada para que genere el WAV
                process.StandardInput.WriteLine(text);
                process.StandardInput.Close();
                process.WaitForExit();

                if (File.Exists(tempWav))
                {
                    using var player = new SoundPlayer(tempWav);
                    player.PlaySync(); // Espera a que termine de hablar antes de pasar a la siguiente frase
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[VOZ] Error en Piper: {ex.Message}");
            }
            finally
            {
                if (File.Exists(tempWav))
                {
                    try { File.Delete(tempWav); } catch { }
                }
            }
        }
    }
}