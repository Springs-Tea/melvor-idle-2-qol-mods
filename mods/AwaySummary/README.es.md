# Resumen de ausencia

Deja a tu personaje entrenando y cambia de aplicación o minimiza el juego. De forma predeterminada,
si vuelves al cabo de al menos 15 minutos, verás cuánto tiempo estuviste fuera y qué pasó.

El resumen muestra la XP y los niveles que ganaste en cada habilidad, la variación del oro y los objetos
que entraron o salieron del banco. Un objeto puede figurar tanto entre las ganancias como entre los gastos.
Las flechas y otros objetos que gastaste del equipo o del cinturón de herramientas se agrupan por separado.
Solo aparecen los cambios. No se cuentan la XP de maestría ni las monedas distintas del oro.

Pasa el cursor sobre un objeto del banco o el oro para ver cuánto tenías al salir, cuánto tenías al
volver y el cambio neto. Si ganaste y gastaste el mismo objeto, ambas filas muestran el mismo saldo.

Al final verás los eventos. Si una actividad se detuvo, se indica la razón que da el juego y cuánto
tiempo había pasado desde que te fuiste. Si moriste y el juego registró una pérdida, verás qué objeto
perdiste y en qué cantidad.

El botón redondo de la derecha vuelve a abrir el último resumen y los ajustes. En **Minutos de ausencia**
elige un número entero del 1 al 1440. Desmarca **Resúmenes de ausencia** para dejar de registrar y
mostrar nuevos resúmenes. Una ausencia más corta conserva el último que tenías. Cambiar de personaje o
reiniciar el juego lo borra. Cuando vuelves después de cerrar el juego o suspender el equipo, el propio
juego muestra su resumen de progreso sin conexión.

Arrastra la ventana para moverla o la esquina inferior derecha para cambiar el tamaño. El botón junto
a la **X** la reduce al título. La posición, el tamaño y ese estado se guardan en `settings.json`.
Si el mod deja de funcionar tras una actualización, busca `[AwaySummary] Stopped` en el registro.

## Instalación e idioma

Para Melvor Idle 2 0.11.9-alpha.6

1. Instala [Melvor Mod Loader](https://www.nexusmods.com/melvoridle2/mods/2) 0.3.2 o posterior.
2. En la biblioteca de Steam, haz clic derecho en Melvor Idle 2 y elige **Administrar → Ver archivos locales**.
3. Extrae el ZIP del mod en esa carpeta. Debe quedar en `mods\AwaySummary\AwaySummary.dll`.
4. En **Propiedades → General → Opciones de lanzamiento**, escribe `-- --qol-language=es` e inicia el juego.

Para comprobar la carga, busca `Mod loaded: AwaySummary` en el archivo `MelvorModLoader.log` junto al juego.
Para actualizar el mod, extrae el nuevo ZIP en el mismo lugar. Para volver al inglés, quita la opción de
idioma y reinicia el juego. Para desinstalarlo, elimina la carpeta `mods\AwaySummary`.

Mod de la comunidad, sin afiliación con Games by Malcs ni Jagex.
