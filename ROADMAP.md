# Fases

| Fase | Estado |
|---|---|
| 1. Referencia | Fork y ramas creados. Build de referencia Windows x64 y smoke test completados. Distribución pendiente. |
| 2. Diagnóstico | Código inicial de benchmark y pruebas añadidos como parches. Pruebas unitarias de métricas superadas en el runner Windows. Faltan marcas GPU, esperas, readbacks, identificación completa y empaquetado del diagnóstico. |
| 3. CPU | AVX2 en refresco como cambio apagado por defecto. CI completó la compilación para Zen 3 y la prueba de equivalencia del comparador en la variante genérica. Faltan medidas físicas, recuento de hilos y evaluación aislada de LTO y codegen units. |
| 4. Memoria | Revisadas rutas de residencia, cargas y descriptores heredadas. Pendiente controlar el trabajo especulativo y medir los presupuestos reales. |
| 5. GPU | Pendiente demostrar equivalencia de indirect draws, copias y traducción wave64 en Turing. |
| 6. Gráficos | Pendientes DLSS SR, FSR y perfiles con opciones verificadas. Ray tracing y FG seguirán apagados como punto de partida. |
| 7. Lanzador | Pendientes GUI en español, ZIP portable y actualización transaccional con rollback. Leila ofrece un lanzador Tauri público como candidato a estudiar. |

Los objetivos de investigación son 8, 10–12, 15–20 y 30 FPS reales. Stable requiere comprobar imagen correcta, estabilidad, partidas y rendimiento en el equipo objetivo.
