using RaceRoomEngineer.Logic;
using RaceRoomEngineer.Models;
using RaceRoomEngineer.Providers;
using RaceRoomEngineer.Services;

ITelemetryProvider provider = new RaceRoomTelemetryProvider();
var fuelCalculator = new FuelCalculator();
var tireMonitor = new TireMonitor(cliffThreshold: 0.35);
var spotter = new Spotter();
var paceTracker = new PaceTracker();
var pitLimiterMonitor = new PitLimiterMonitor();
var pitExitMonitor = new PitExitMonitor();
var voice = new VoiceService();

TelemetryData? latestData = null;

var voiceCommands = new VoiceCommandService(action =>
{
    if (latestData == null) return;

    int remainingLaps = Math.Max(0, latestData.TotalLaps - latestData.CompletedLaps);

    switch (action)
    {
        case "damage":
            voice.Speak(pitExitMonitor.GetDamageReport(latestData));
            break;

        case "tires":
            var wear = new[]
            {
                latestData.TireWearFL,
                latestData.TireWearFR,
                latestData.TireWearRL,
                latestData.TireWearRR
            };
            double minWear = Math.Round(wear.Min() * 100);
            voice.Speak($"el neumático más desgastado está al {minWear} por ciento");
            break;

        case "fuel":
            double lapsLeft = fuelCalculator.AverageFuelPerLap > 0
                ? Math.Floor(latestData.FuelLeft / fuelCalculator.AverageFuelPerLap)
                : 0;
            voice.Speak($"te quedan {Math.Round(latestData.FuelLeft, 1)} litros, unas {lapsLeft} vueltas");
            break;

        case "time_remaining":
            voice.Speak($"faltan {remainingLaps} vueltas para terminar");
            break;

        case "pit_window":
            if (fuelCalculator.AverageFuelPerLap > 0)
            {
                int fuelLaps = (int)Math.Floor(latestData.FuelLeft / fuelCalculator.AverageFuelPerLap);
                if (fuelLaps >= remainingLaps)
                    voice.Speak("llegas hasta el final sin parar");
                else
                    voice.Speak($"tienes gasolina para {fuelLaps} vueltas, tendrás que parar antes");
            }
            else
            {
                voice.Speak("todavía estoy calculando el consumo");
            }
            break;

        case "pace":
            voice.Speak(paceTracker.GetPaceReport());
            break;
    }
});

Console.WriteLine("=== RaceRoom Engineer Iniciado (Modo Simulado) ===");
Console.WriteLine("Elige el modo de micrófono:");
Console.WriteLine("  1 - Micrófono abierto continuo");
Console.WriteLine("  2 - Pulsar para hablar (Push-to-Talk)");
Console.Write("Opción (1 o 2): ");

string? option = Console.ReadLine();
bool usePushToTalk = option?.Trim() == "2";
ConsoleKey? pttKey = null;

if (usePushToTalk)
{
    Console.Write("Pulsa la tecla que quieras usar para hablar: ");
    pttKey = Console.ReadKey(intercept: true).Key;
    Console.WriteLine($"\nTecla asignada: {pttKey}");
}

voice.Speak("Ingeniero de pista conectado.");
voiceCommands.Start(usePushToTalk);

while (true)
{
    var data = provider.GetLatestData();
    latestData = data;

    // Prioridad 1: Spotter (seguridad en pista)
    var spotterAlert = spotter.ProcessTelemetry(data);
    if (!string.IsNullOrEmpty(spotterAlert))
        voice.Speak(spotterAlert);

    // Prioridad 2: Limitador de boxes
    var pitLimiterAlert = pitLimiterMonitor.ProcessTelemetry(data);
    if (!string.IsNullOrEmpty(pitLimiterAlert))
        voice.Speak(pitLimiterAlert);

    // Prioridad 3: Parte al salir de boxes
    var pitExitAlert = pitExitMonitor.ProcessTelemetry(data, fuelCalculator.AverageFuelPerLap);
    if (!string.IsNullOrEmpty(pitExitAlert))
        voice.Speak(pitExitAlert);

    // Prioridad 4: Combustible
    var fuelAlert = fuelCalculator.ProcessTelemetry(data);
    if (!string.IsNullOrEmpty(fuelAlert))
        voice.Speak(fuelAlert);

    // Prioridad 5: Neumáticos
    var tireAlert = tireMonitor.ProcessTelemetry(data);
    if (!string.IsNullOrEmpty(tireAlert))
        voice.Speak(tireAlert);

    // Prioridad 6: Ritmo de rivales (actualizamos en silencio)
    paceTracker.UpdateTelemetry(data);

    // Teclas de micrófono y respaldo
    if (Console.KeyAvailable)
    {
        var key = Console.ReadKey(intercept: true).Key;
        if (usePushToTalk && pttKey.HasValue && key == pttKey.Value)
        {
            voiceCommands.TriggerPushToTalk();
        }
        else if (key == ConsoleKey.R)
        {
            voice.Speak(paceTracker.GetPaceReport());
        }
        else if (key == ConsoleKey.D)
        {
            voice.Speak(pitExitMonitor.GetDamageReport(data));
        }
    }

    Thread.Sleep(200);
}