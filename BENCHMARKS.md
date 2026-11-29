# Benchmark inicial

Requiere la variante experimental con `--features diagnostics`. En PowerShell, desde el directorio de la instalación y con un motor disponible para uso autorizado:

```powershell
$env:VICTORY_GAME_DIR = 'D:\GTA VI v1.0.2.1'
$env:VICTORY_CACHE_DIR = 'C:\VIctory-JC-Cache'
$env:VICTORY_JC_BENCHMARK_DIR = 'D:\VIctory-JC\Logs'
$env:VICTORY_JC_BENCHMARK_SECONDS = '90'
$env:VICTORY_DATA_DIR = 'D:\VIctory-JC\Data'
$env:VICTORY_PANEL = '0'
$env:VICTORY_LOG = 'info'
.\Play-4GB-VRAM.cmd
```

Al entrar en la escena acordada, enfocar la ventana del juego y pulsar F4. La duración admitida es 60–120 segundos y el valor predeterminado es 90. Mantener F4 brevemente si la cadencia es muy baja. F3 alterna el overlay heredado. Para comparar, dejarlo apagado. Repetir tres veces con la misma partida, punto de inicio, recorrido, giro de cámara y controlador. Ejecutar una tanda con caché caliente y registrar aparte la primera carga con caché fría. Guardar copias privadas de las partidas antes de comparar motores.

Se escribe un directorio `benchmark-…` con `summary.txt`, `frames.csv` y `memory.csv`. El resumen incluye FPS medios, mínimo instantáneo y 1% low como inverso de la media del 1% de intervalos más lentos. Los percentiles son P50, P95 y P99 por rango más próximo. El contador de draws es un delta de los comandos que el host contabiliza. La consulta DXGI recoge uso y presupuesto del proceso, con valores vacíos si no puede consultarlos. El volcado se hace al terminar la ventana de medición. Si el motor deja de llamar a Present y se cierra, la sesión puede quedar sin informe.

La métrica inicial se llama `title_present_intervals`. Una llamada a Present se puede producir con la pantalla negra o con composición pendiente. Los FPS de ese contador requieren corroborar imagen y presentación del host. GPU por timestamps, CPU total por fotograma, espera de fence, latencia de readback, descartes, bytes de transferencia y tiempos de compilación todavía no se exportan individualmente. Usar las trazas heredadas para investigarlos. El informe recoge parámetros gráficos seleccionados y el identificador de CPU. La identificación completa de la GPU y la exportación automática ZIP quedan pendientes. Puede comprimirse solo la carpeta del informe con `Compress-Archive`.

Para comparar el segundo parche, alternar `VICTORY_JC_AVX2_REFRESH` entre `0` y `1` en la misma build. Para comparar genérica y Zen 3, dejar ese interruptor igual en ambas. Registrar si hubo imagen correcta, geometría visible, tiempos de carga y errores. Las pruebas antiguas de 3,4–5 FPS son antecedentes sujetos a versiones y ajustes distintos.
