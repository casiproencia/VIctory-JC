# VIctory-JC al 29 de noviembre de 2026

Fork de [VIctory-LITE](https://github.com/vix0e0e/VIctory-LITE) en [casiproencia/VIctory-JC](https://github.com/casiproencia/VIctory-JC). Se preservó el historial. La referencia usa el commit `f702b8022a9f525787af5f804e97ec0b4cb2e5dd`, identificado como v5.3 en el historial. Git no devolvió etiquetas en el origen.

| Rama | Uso y estado |
|---|---|
| main | Desarrollo y workflow de referencia |
| upstream | Árbol original v5.3 fijado en el commit indicado |
| experimental | Serie de parches y workflow que la aplica a un árbol temporal antes de compilar |
| opt/avx2-refresh | Cambio de código AVX2 aislado en `4ebe06a` |
| stable | Rama reservada, sin versiones verificadas en el equipo |

La [ejecución de referencia](https://github.com/casiproencia/VIctory-JC/actions/runs/46310675634) terminó correctamente en Windows x64 MSVC y generó SHA256 en el registro. Incluyó pruebas unitarias de formatos y shaders y un arranque de `victory.exe --help`. La [segunda ejecución experimental](https://github.com/casiproencia/VIctory-JC/actions/runs/46312176490) compiló las variantes genérica y Zen 3. La primera detectó una dependencia faltante del benchmark, corregida en `3bf3e2d`. Las pruebas específicas de métricas y equivalencia AVX2 pasaron en la variante genérica. En ambas variantes se registró SHA256. La variante Zen 3 se compiló con `-C target-cpu=znver3` y se reservó su ejecución para el hardware objetivo.

La primera serie contiene dos commits independientes. El primero instrumenta las llamadas Present del título. El segundo añade una ruta optativa de comparación AVX2 durante el refresco de copias de buffers. Ambos se pueden revertir por commit tras aplicar la serie con Git. El port conserva las condiciones de la GPL-3.0-or-later del código base.

La referencia original incorpora las tablas BCPack mediante `include_bytes!`. La [política de activos](https://github.com/vix0e0e/VIctory-LITE/blob/f702b8022a9f525787af5f804e97ec0b4cb2e5dd/docs/asset-policy.md) excluye esas tablas de la licencia del código. La [prueba portable Zen 3](https://github.com/casiproencia/VIctory-JC/actions/runs/46314058721) carga las tablas desde un archivo externo y se compiló después de retirar los datos de sus entradas. El auxiliar comprobado en CI obtiene los bytes de una copia local y verifica su SHA256. La descarga de prueba contiene el motor, el auxiliar, los scripts y el código correspondiente. `victory.exe --help` pasó en Windows x64. El juego queda pendiente de ejecutar en el equipo objetivo.

SHA256 del ZIP: `5d2cbb44c028c1bf9acdaedbf1d9257b666f8d207ea395a1bff3de15681f1a37`.
