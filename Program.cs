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
    if (latestData == null || latestData.FuelCapacity <= 0)
    {
        voice.Speak("Todavia no estoy recibiendo telemetria de la pista.");
        return;
    }

    bool isLapRace = latestData.TotalLaps > 0;
    int remainingLaps = isLapRace
        ? Math.Max(0, latestData.TotalLaps - latestData.CompletedLaps)
        : fuelCalculator.EstimatedRemainingLaps;

    switch (action)
    {
        case "damage":
            voice.Speak(pitExitMonitor.GetDamageReport(latestData));
            break;

        case "tires":
            int fl = (int)Math.Round(latestData.TireWearFL * 100);
            int fr = (int)Math.Round(latestData.TireWearFR * 100);
            int rl = (int)Math.Round(latestData.TireWearRL * 100);
            int rr = (int)Math.Round(latestData.TireWearRR * 100);
            voice.Speak($"Delantera izquierda al {fl}, delantera derecha al {fr}, trasera izquierda al {rl} y trasera derecha al {rr} por ciento.");
            break;

        case "fuel":
            double fuelLeft = Math.Round(latestData.FuelLeft, 1);
            if (fuelCalculator.AverageFuelPerLap > 0)
            {
                double lapsLeft = Math.Floor(latestData.FuelLeft / fuelCalculator.AverageFuelPerLap);
                voice.Speak($"Te quedan {fuelLeft} litros, unas {lapsLeft} vueltas.");
            }
            else
            {
                voice.Speak($"Te quedan {fuelLeft} litros. Todavia estoy calculando el consumo por vuelta.");
            }
            break;

        case "time_remaining":
            if (isLapRace)
                voice.Speak($"Faltan {remainingLaps} vueltas para terminar.");
            else if (latestData.SessionTimeRemaining > 0)
            {
                int minutos = (int)Math.Ceiling(latestData.SessionTimeRemaining / 60.0);
                if (remainingLaps > 0)
                    voice.Speak($"Quedan unos {minutos} minutos, aproximadamente {remainingLaps} vueltas.");
                else
                    voice.Speak($"Quedan unos {minutos} minutos. Aun estoy calculando las vueltas restantes.");
            }
            else if (remainingLaps > 0)
                voice.Speak($"Faltan aproximadamente {remainingLaps} vueltas.");
            else
                voice.Speak("Todavia estoy calculando el tiempo restante.");
            break;

        case "pit_window":
            if (fuelCalculator.AverageFuelPerLap <= 0)
            {
                voice.Speak("Todavia estoy calculando el consumo.");
                break;
            }

            int fuelLaps = (int)Math.Floor(latestData.FuelLeft / fuelCalculator.AverageFuelPerLap);

            if (remainingLaps <= 0)
                voice.Speak($"Tienes gasolina para unas {fuelLaps} vueltas, pero aun estoy calculando lo que falta de carrera.");
            else if (fuelLaps >= remainingLaps)
                voice.Speak("Llegas hasta el final sin parar.");
            else
                voice.Speak($"Tienes gasolina para {fuelLaps} vueltas y faltan unas {remainingLaps}. Tendras que parar antes.");
            break;

        case "pace":
            voice.Speak(paceTracker.GetPaceReport());
            break;
    }
});

Console.WriteLine("=== RaceRoom Engineer Iniciado ===");
Console.WriteLine("Elige el modo de microfono:");
Console.WriteLine("  1 - Microfono abierto continuo");
Console.WriteLine("  2 - Pulsar para hablar (Push-to-Talk)");
Console.Write("Opcion (1 o 2): ");

string? option = Console.ReadLine();
bool usePushToTalk = option?.Trim() == "2";
ConsoleKey? pttKey = null;

if (usePushToTalk)
{
    Console.Write("Pulsa la tecla que quieras usar para hablar: ");
    pttKey = Console.ReadKey(intercept: true).Key;
    Console.WriteLine("\nTecla asignada: " + pttKey);
}

voice.Speak("Ingeniero de pista conectado.");
voiceCommands.Start(usePushToTalk);

bool waitingMessageShown = false;
int debugCounter = 0;

while (true)
{
    var data = provider.GetLatestData();
    latestData = data;

    // Si RaceRoom esta cerrado o en menu (sin telemetria real), no lanzamos alertas
    if (data.FuelCapacity <= 0)
    {
        if (!waitingMessageShown)
        {
            Console.WriteLine("[ESPERANDO] RaceRoom cerrado o en menu...");
            waitingMessageShown = true;
        }
        Thread.Sleep(500);
        continue;
    }

    // En cuanto entramos a pista, reseteamos el aviso por si luego volvemos al menu
    waitingMessageShown = false;

    // DEBUG: imprime valores reales cada ~2 segundos (10 ciclos de 200ms)
    debugCounter++;
    if (debugCounter >= 10)
    {
        debugCounter = 0;
        Console.WriteLine(
            "[DEBUG] Vuelta: " + data.CompletedLaps + "/" + data.TotalLaps +
            " | Gas: " + data.FuelLeft.ToString("F2") + "/" + data.FuelCapacity.ToString("F2") +
            " | Ruedas FL/FR/RL/RR: " +
            data.TireWearFL.ToString("F2") + "/" +
            data.TireWearFR.ToString("F2") + "/" +
            data.TireWearRL.ToString("F2") + "/" +
            data.TireWearRR.ToString("F2") +
            " | Vel: " + data.CarSpeedKmh.ToString("F0") + " km/h"
        );
    }

    // Prioridad 1: Spotter (seguridad en pista)
    var spotterAlert = spotter.ProcessTelemetry(data);
    if (!string.IsNullOrEmpty(spotterAlert))
        voice.Speak(spotterAlert);

    // Prioridad 2: Limitador de boxes (avisa en sector 3 si toca parar)
    bool shouldPitThisLap = fuelCalculator.AverageFuelPerLap > 0
        && (data.FuelLeft / fuelCalculator.AverageFuelPerLap) <= 2.0;
    var pitLimiterAlert = pitLimiterMonitor.ProcessTelemetry(data, shouldPitThisLap);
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

    // Prioridad 5: Neumaticos
    var tireAlert = tireMonitor.ProcessTelemetry(data);
    if (!string.IsNullOrEmpty(tireAlert))
        voice.Speak(tireAlert);

    // Prioridad 6: Ritmo de rivales (actualizamos en silencio)
    paceTracker.UpdateTelemetry(data);

    // Teclas de microfono y respaldo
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