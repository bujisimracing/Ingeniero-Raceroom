# RaceRoom Engineer — versión v1.0

Ingeniero de pista y spotter por voz en español para **RaceRoom Racing Experience**, ligero, 100% local y autocontenido.

## Características de la v1.0
- **Voz neuronal offline (Piper TTS):** locución natural en español sin depender de internet ni de las voces robóticas por defecto de Windows.
- **Comandos de voz personalizables:** reconocimiento en español mediante `System.Speech` con gramática cerrada para evitar falsos positivos con el ruido del motor o del volante.
- **Modos de micrófono a elegir:** micrófono abierto continuo o modo **Pulsar para hablar (Push-to-Talk)** de un solo toque con la tecla que elijas.
- **Módulos de ingeniería en pista:**
  - Spotter / radar lateral de seguridad.
  - Monitor y aviso de limitador de boxes.
  - Parte automático al salir de boxes y reporte de daños.
  - Cálculo de combustible restante y vueltas estimadas.
  - Monitor de desgaste de neumáticos (*cliff*).
  - Seguimiento de ritmo de rivales.

> **Nota:** Esta versión v1.0 funciona actualmente con el proveedor de telemetría simulada. La conexión a la memoria compartida real de RaceRoom (`R3E.cs`) y la interfaz gráfica llegarán en próximas actualizaciones.

## Cómo usarlo (para jugadores)
1. Descarga **`RaceRoomEngineer-v1.0.zip`** desde la sección de [Releases](../../releases).
2. Descomprime la carpeta donde prefieras.
3. Ejecuta **`RaceRoomEngineer.exe`**.
4. Elige si prefieres el micrófono en modo continuo (**1**) o con tecla de pulsar para hablar (**2**).

### Requisito en Windows
Para que funcione el reconocimiento de voz por micrófono, asegúrate de tener instalado el paquete de idioma **Español** en **Configuración de Windows → Hora e idioma → Voz**.

## Cómo personalizar los comandos de voz
Puedes añadir o cambiar las frases que reconoce el ingeniero editando el archivo **`commands.json`** (está al lado del `.exe`) con el Bloc de notas, sin necesidad de recompilar nada:

```json
{
  "damage": ["daños", "estado del coche", "cómo está el coche", "tengo daños"],
  "tires": ["neumáticos", "estado de neumáticos", "cómo están los neumáticos", "gomas"],
  "fuel": ["combustible", "gasolina", "cuánto combustible queda", "cómo vamos de gasolina"],
  "time_remaining": ["cuánto falta para terminar", "cuánto queda", "vueltas restantes", "cuántas vueltas quedan"],
  "pit_window": ["cuánto falta para parar", "cuándo entro", "cuándo paro", "parada en boxes"],
  "pace": ["ritmo", "cómo vamos de ritmo", "ritmo de carrera", "cómo van los rivales"]
}