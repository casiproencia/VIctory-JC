# VIctory-JC

Capa de compatibilidad experimental para ejecutar en Windows 11 x64 la versión de Xbox Series que el usuario ya tiene. Deriva de VIctory-LITE v5.3 y está orientada al Ryzen 5 5600X, la RTX 2060 SUPER de 8 GB y los equipos con 16 GB de RAM. La primera prueba tiene un objetivo concreto: comprobar si aparecen el menú, el sonido y la imagen 3D.

## Descargar la prueba de arranque

1. Inicia sesión en GitHub y abre la [compilación de prueba para Windows](https://github.com/casiproencia/VIctory-JC/actions/runs/46314058721). La compilación terminó correctamente. En **Artifacts** encontrarás [VIctory-JC-Prueba-Windows-Zen3](https://github.com/casiproencia/VIctory-JC/actions/runs/46314058721/artifacts/15331606035).
2. Descomprime el ZIP completo en una carpeta nueva, por ejemplo `D:\VIctory-JC-Prueba`.
3. Abre **Probar.cmd**. La primera vez, cuando lo pida, arrastra a esa ventana el **victory.exe de VIctory-LITE v5.3** que ya tengas y pulsa Intro. Usa el ejecutable del port anterior, distinto del ejecutable del juego. Si ya tienes un `bcpack-tables.bin` compatible, también puedes indicarlo.
4. Si tu juego está en `D:\GTA VI v1.0.2.1`, el lanzador lo buscará ahí. Si está en otro lugar, indica la carpeta que contiene `game_scarlett_master.exe`.
5. Deja que cargue, comprueba el menú y entra en el mundo. Apunta si se oye el audio, si aparecen los subtítulos y si ves personajes, vehículos y escenario. La primera carga puede tardar mientras se traducen shaders y se crean pipelines.

El auxiliar lee el archivo de VIctory-LITE, busca las tablas BCPack esperadas y comprueba su SHA256 antes de escribir una copia en la carpeta nueva. En los siguientes arranques reutiliza esa copia. La descarga incluye el ejecutable de VIctory-JC y el auxiliar. Las tablas y los archivos del juego proceden de tus propios archivos. Necesitas Windows 11, los archivos del juego y una copia local compatible para preparar las tablas. Rust y Visual Studio se usan exclusivamente en la compilación remota.

Si el ejecutable anterior está dentro de un ZIP, descomprímelo primero. Se comprobó la coincidencia exacta de las tablas con el archivo `VIctory-LITE-v5.3/victory.exe` de la distribución v5.3 examinada. Si el auxiliar indica que las tablas son de otra versión, usa el ejecutable original de VIctory-LITE v5.3 o un archivo de tablas compatible. El auxiliar rechaza el archivo si el SHA256 no coincide.

## Qué incluye el ZIP

| Archivo | Para qué sirve |
|---|---|
| `Probar.cmd` | Configura las rutas de esta prueba e inicia VIctory-JC |
| `victory.exe` | Motor para Windows x64 compilado con el objetivo Zen 3 |
| `Preparar-Tablas.exe` | Obtiene y verifica las tablas de una copia local compatible |
| `Play-4GB-VRAM.cmd` | Lanzador de VIctory-LITE que aplica la configuración inicial de Series S |
| `LEEME-PRUEBA.txt` | Instrucciones que puedes consultar sin conexión |
| `BUILD.txt` y `SHA256SUMS.txt` | Identificación de la build y hashes de los archivos |
| `VIctory-JC-Fuente.zip` y `LICENSE` | Código correspondiente y licencia |

## Rutas y configuración

| Dato | Valor inicial |
|---|---|
| Juego | `D:\GTA VI v1.0.2.1\game_scarlett_master.exe` |
| Instalación | Carpeta nueva elegida al descomprimir |
| Caché | `C:\VIctory-JC-Cache` |
| Datos y partidas de prueba | Subcarpeta `Data` de VIctory-JC |
| Informes | Subcarpeta `Logs` de VIctory-JC |
| Perfil | Xbox Series S |
| Imagen | Salida 1920 × 1080 y escala 0,5 para la escena 3D |
| Generación de fotogramas | Desactivada en esta prueba |
| Comparación AVX2 experimental | Desactivada para la primera prueba |

Para usar otra caché, carpeta de datos o de registros, define `VICTORY_CACHE_DIR`, `VICTORY_DATA_DIR` o `VICTORY_JC_BENCHMARK_DIR` antes de abrir el lanzador. La primera ejecución puede mostrar un perfil nuevo porque usa `Data` propia. Si necesitas reproducir un punto de una partida previa, conserva una copia de seguridad y trabaja con una copia de esa partida en `Data`. Las demás instalaciones quedan fuera de esas rutas.

## Benchmark y pantalla negra

- **F3** muestra u oculta el overlay. Arranca apagado.
- **F4** empieza una captura de unos 90 segundos. Úsalo al entrar en la escena que quieras medir. A una cadencia muy baja puede hacer falta mantenerlo pulsado brevemente. Al terminar, busca `summary.txt`, `frames.csv` y `memory.csv` dentro de `Logs\benchmark-…`.
- Anota la escena, cuánto tardó en cargar y qué se veía. Si hay sonido y un contador de FPS con pantalla negra, el motor puede estar llamando a Present sin producir una escena 3D visible.
- Para comparar resultados, usa el mismo punto de guardado, el mismo recorrido y el mismo estado de caché. Haz por separado la prueba inicial con caché vacía y las siguientes con caché caliente.
- Si falla el arranque, copia el mensaje de la ventana. Si llega al mundo y la imagen falla, indica si ves menú, subtítulos o solamente una pantalla negra antes de cerrar.

La captura inicial mide intervalos entre llamadas del título a Present, estadísticas de tiempos, draw calls contabilizadas, RAM y presupuestos DXGI. La medición de GPU por fotograma, esperas de fence y readback, y la confirmación de fotogramas visibles quedan para una revisión posterior. [Método y límites](BENCHMARKS.md).

## Estado del desarrollo

| Trabajo | Estado |
|---|---|
| Referencia de VIctory-LITE | Compiló en Windows y pasó las pruebas de formatos, shaders y ejecución de la ayuda del CLI |
| Diagnóstico | Compilaron las variantes genérica y Zen 3. Pasaron las pruebas unitarias de métricas de la variante genérica |
| CPU | Cambio AVX2 aislado y desactivable para comparar durante el refresco de buffers. Equivalencia con el comparador escalar comprobada en tests |
| Prueba portable | Build Zen 3 con las tablas BCPack como archivo externo |
| Validación física | Pendiente verificar arranque, imagen, estabilidad y FPS en el equipo objetivo |
| DLSS, FSR, perfiles, lanzador gráfico y actualizador | Pendientes de integración y prueba |

La base exacta es [VIctory-LITE v5.3, commit f702b80](https://github.com/vix0e0e/VIctory-LITE/tree/f702b8022a9f525787af5f804e97ec0b4cb2e5dd). La rama `upstream` conserva esa referencia. `main` contiene el estado del proyecto, `experimental` prueba los cambios de motor y `stable` queda reservada para una versión validada físicamente.

- [Estado del proyecto](PROJECT_STATE.md) · [Hoja de ruta](ROADMAP.md) · [Siguiente trabajo](NEXT_STEPS.md)
- [Equipo y configuración](HARDWARE.md) · [Optimizaciones y comparativa de ports](OPTIMIZATIONS.md) · [Problemas conocidos](KNOWN_ISSUES.md)
- [Seguimiento de repositorios](UPSTREAM_TRACKING.md) · [Política de activos](docs/asset-policy.md)

## macOS

La descarga actual es para Windows x64. Para investigar Apple Silicon se partiría de la versión de Xbox, porque VIctory-JC ya implementa parte de sus servicios y traduce sus shaders a DXIL. Una primera comprobación de compatibilidad en macOS necesitaría una compilación Windows x64 genérica y un entorno Wine con traducción de DirectX a Metal. El objetivo inicial sería obtener registros de arranque, comprobar la creación del dispositivo y renderizar una escena sencilla. La versión de PS5 necesita su propio cargador y su propia adaptación de servicios y gráficos.

## Créditos y licencia

Proyecto derivado de VIctory-LITE de vix0e0e y de VIctory de Marvisak, con el trabajo de sus contribuidores. El experimento de refresco AVX2 toma como referencia el parche 0027 de Leila, de tshadofr. Los créditos completos y las notas de la base se conservan en el [README original fijado a v5.3](https://github.com/vix0e0e/VIctory-LITE/blob/f702b8022a9f525787af5f804e97ec0b4cb2e5dd/README.md).

Código GPL-3.0-or-later según [LICENSE](LICENSE). Las tablas BCPack tienen un tratamiento separado en la política de activos de la base. El paquete de arranque las carga como archivo externo.
