# Equipo objetivo y configuración de referencia

| Componente | Configuración indicada |
|---|---|
| CPU | Ryzen 5 5600X Zen 3, 6 núcleos y 12 hilos |
| Placa | Gigabyte A520M S2H |
| GPU | RTX 2060 SUPER, Turing, 8 GB GDDR6 |
| Memoria | Patriot Viper Steel 2 × 8 GB DDR4-3600 CL17 |
| Discos | NVMe 1 TB y Kingston SSD SATA 512 GB |
| Memoria virtual | Archivo de paginación de 24 GB en el NVMe |
| SO y salida | Windows 11 x64, 1920 × 1080 |
| Juego | `D:\GTA VI v1.0.2.1\game_scarlett_master.exe` |
| Instalación propuesta | `D:\VIctory-JC` |
| Caché propuesta | `C:\VIctory-JC-Cache` |
| Registros propuestos | `D:\VIctory-JC\Logs` |

Para la referencia, usar el perfil heredado de LITE `Play-4GB-VRAM.cmd` con apagado de ray tracing, salida 1080p y escala 0,5. Este arranque aplica los límites originales de texturas de 4 GB. Conviene conservarlos en la primera comparación y evaluar su impacto por separado.

GIGABYTE especifica PCIe 3.0 x16 desde la CPU y M.2 PCIe 3.0 x4 en la revisión 1.x. La DDR4-3600 figura como O.C. La frecuencia efectiva, la revisión de placa y el enlace negociado deben verificarse en el equipo. La disponibilidad efectiva de Resizable BAR depende de placa, BIOS, GPU y controlador. No se ha detectado su estado en este PC. Evitar mandar a memoria compartida datos leídos repetidamente por la GPU si el perfil confirma presión y transferencias. [Especificaciones de GIGABYTE](https://www.gigabyte.com/Motherboard/A520M-S2H-rev-1x/sp)

Los 24 GB de paginación amplían el margen de commit del sistema. Los 16 GB físicos y el conjunto residente son métricas separadas. Medir en DXGI el uso y los presupuestos local y no local por proceso. Registrar el controlador y el modelo de adaptador al iniciar la futura prueba. [QueryVideoMemoryInfo](https://learn.microsoft.com/es-es/windows/win32/api/dxgi1_4/nf-dxgi1_4-idxgiadapter3-queryvideomemoryinfo)
