using System.Globalization;
using System.Speech.Recognition;
using System.Text.Json;

namespace RaceRoomEngineer.Services
{
    public class VoiceCommandService
    {
        private SpeechRecognitionEngine? _recognizer;
        private readonly Action<string> _onActionTriggered;
        private readonly Dictionary<string, string> _phraseToAction = new();
        private bool _isListening;
        private bool _isPushToTalk;

        public VoiceCommandService(Action<string> onActionTriggered)
        {
            _onActionTriggered = onActionTriggered;
        }

        public void Start(bool pushToTalk = false)
        {
            _isPushToTalk = pushToTalk;

            try
            {
                var config = LoadCommandsConfig();

                var spanishCulture = SpeechRecognitionEngine.InstalledRecognizers()
                    .FirstOrDefault(r => r.Culture.TwoLetterISOLanguageName == "es")?.Culture
                    ?? new CultureInfo("es-ES");

                _recognizer = new SpeechRecognitionEngine(spanishCulture);

                var choices = new Choices();
                foreach (var (action, phrases) in config)
                {
                    foreach (var phrase in phrases)
                    {
                        var clean = phrase.Trim().ToLowerInvariant();
                        if (string.IsNullOrEmpty(clean)) continue;

                        _phraseToAction[clean] = action;
                        choices.Add(clean);
                    }
                }

                var grammarBuilder = new GrammarBuilder(choices) { Culture = spanishCulture };
                _recognizer.LoadGrammar(new Grammar(grammarBuilder));
                _recognizer.SetInputToDefaultAudioDevice();

                _recognizer.SpeechRecognized += (sender, e) =>
                {
                    if (e.Result.Confidence >= 0.60f)
                    {
                        string text = e.Result.Text.ToLowerInvariant();
                        Console.WriteLine($"[MIC]: \"{text}\" (confianza: {e.Result.Confidence:P0})");

                        if (_phraseToAction.TryGetValue(text, out var action))
                            _onActionTriggered(action);
                    }

                    if (_isPushToTalk)
                        _isListening = false;
                };

                _recognizer.RecognizeCompleted += (sender, e) =>
                {
                    if (_isPushToTalk)
                        _isListening = false;
                };

                if (_isPushToTalk)
                {
                    Console.WriteLine($"[MIC]: Modo Pulsar para Hablar listo ({_phraseToAction.Count} comandos en {spanishCulture.DisplayName}).");
                }
                else
                {
                    _recognizer.RecognizeAsync(RecognizeMode.Multiple);
                    _isListening = true;
                    Console.WriteLine($"[MIC]: Escuchando en continuo ({_phraseToAction.Count} comandos en {spanishCulture.DisplayName})...");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[MIC ERROR]: No se pudo iniciar el reconocimiento de voz: {ex.Message}");
            }
        }

        public void TriggerPushToTalk()
        {
            if (!_isPushToTalk || _recognizer == null || _isListening) return;

            try
            {
                _isListening = true;
                Console.WriteLine("[MIC]: Escuchando...");
                _recognizer.RecognizeAsync(RecognizeMode.Single);
            }
            catch
            {
                _isListening = false;
            }
        }

        private static Dictionary<string, List<string>> LoadCommandsConfig()
        {
            string path = Path.Combine(AppContext.BaseDirectory, "commands.json");
            if (!File.Exists(path))
                path = Path.Combine(Directory.GetCurrentDirectory(), "commands.json");

            if (File.Exists(path))
            {
                try
                {
                    var json = File.ReadAllText(path);
                    var data = JsonSerializer.Deserialize<Dictionary<string, List<string>>>(json);
                    if (data != null && data.Count > 0)
                    {
                        Console.WriteLine($"[MIC]: Comandos cargados desde {path}");
                        return data;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[MIC AVISO]: Error leyendo commands.json ({ex.Message}). Usando valores por defecto.");
                }
            }

            return GetDefaultCommands();
        }

        private static Dictionary<string, List<string>> GetDefaultCommands()
        {
            return new Dictionary<string, List<string>>
            {
                ["damage"] = new() { "daños", "estado del coche", "cómo está el coche", "tengo daños" },
                ["tires"] = new() { "neumáticos", "estado de neumáticos", "cómo están los neumáticos", "gomas" },
                ["fuel"] = new() { "combustible", "gasolina", "cuánto combustible queda", "cómo vamos de gasolina" },
                ["time_remaining"] = new() { "cuánto falta para terminar", "cuánto queda", "vueltas restantes", "cuántas vueltas quedan" },
                ["pit_window"] = new() { "cuánto falta para parar", "cuándo entro", "cuándo paro", "parada en boxes" },
                ["pace"] = new() { "ritmo", "cómo vamos de ritmo", "ritmo de carrera", "cómo van los rivales" }
            };
        }

        public void Stop()
        {
            _recognizer?.RecognizeAsyncStop();
            _recognizer?.Dispose();
        }
    }
}