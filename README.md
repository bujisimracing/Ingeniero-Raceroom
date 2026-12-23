# RaceRoom Engineer

Ingeniero de pista y spotter por voz en español para **RaceRoom Racing Experience**. Ligero, local y autocontenido: funciona directamente en tu PC sin depender de internet ni de servidores externos.

> El proyecto está en desarrollo activo y recibe mejoras y nuevas funciones de forma continua. Para ver los cambios de cada actualización, consulta la sección de [Releases](../../releases).

## Qué ofrece

- **Voz neuronal offline (Piper TTS):** locución natural en español sin usar las voces robóticas por defecto de Windows.
- **Comandos de voz personalizables:** reconocimiento de voz en español mediante `System.Speech` con gramática cerrada, pensado para evitar falsos positivos con el ruido del motor o del volante.
- **Dos modos de micrófono:** escucha continua o **Pulsar para hablar (Push-to-Talk)** con la tecla que elijas.
- **Telemetría en tiempo real de RaceRoom:** lectura directa de la memoria compartida del juego para asistirte durante la sesión:
  - Spotter y avisos de seguridad en pista.
  - Gestión de combustible, consumo por vuelta y estimación de vueltas restantes (tanto en carreras por vueltas como por tiempo).
  - Monitor de desgaste de neumáticos (*cliff*).
  - Avisos de boxes y limitador de velocidad.
  - Reporte de daños y parte al salir de boxes.
  - Seguimiento de ritmo de rivales.

## Cómo usarlo

1. Descarga la **última versión** disponible en la sección de [Releases](../../releases).
2. Descomprime el archivo en la carpeta que prefieras.
3. Ejecuta **`RaceRoomEngineer.exe`**.
4. Elige si prefieres el micrófono en modo continuo (**1**) o **Pulsar para hablar** (**2**).
5. Abre RaceRoom y sal a pista; el ingeniero se conectará automáticamente.

### Requisito en Windows
Para que funcione el reconocimiento de voz por micrófono, asegúrate de tener instalado el paquete de idioma **Español** en **Configuración de Windows → Hora e idioma → Voz**.

## Personalizar los comandos de voz

Puedes añadir, borrar o cambiar las frases que reconoce el ingeniero editando el archivo **`commands.json`** (situado junto al ejecutable), sin necesidad de tocar código ni recompilar nada.

Tienes las instrucciones paso a paso en **`guiaComandosVoz.txt`**.

## Próximas mejoras

La herramienta sigue evolucionando a partir de pruebas reales en pista. Entre las ideas previstas para futuras actualizaciones están:
- Cálculo de gasolina de salida desde sesiones de práctica.
- Avisos de banderas en pista y notificación de última vuelta.
- Estrategia interactiva en boxes (arriesgar o asegurar).
- Avisos de incidentes y tráfico lento en el sector delantero.
- Diferencias en tiempo real (*gaps*) y evolución de ritmo respecto a los rivales.
- Gestión de temperaturas y presiones de neumáticos.
- Resumen post-carrera o por stint (mejor vuelta, consumo medio y desgaste).
- Perfiles de nivel de detalle del ingeniero (modo silencioso solo con alertas críticas o modo completo).
- Interfaz gráfica ligera o icono en la bandeja del sistema para configurar micrófono, volumen y tecla Push-to-Talk.