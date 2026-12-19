# Metas de combate

Pulsa **F10** o el botón redondo de la derecha para ver las habilidades que están ganando XP en combate.
Para cada una verás el nivel actual, la XP por hora y cuánto falta para llegar al nivel que elijas.
Escribe la meta en su casilla. Cada personaje conserva sus propios objetivos.

Pasa el cursor sobre la XP por hora o el tiempo restante para ver cuánta XP falta para el siguiente
nivel. Si elegiste una meta más alta, la segunda línea muestra la XP que falta para alcanzarla.

Por ejemplo, si tu habilidad de Puntos de vida está en el nivel 28, elige el 29. La barra muestra el avance
desde el inicio del nivel actual hasta la meta. La estimación se actualiza conforme ganas XP. Si acabas
de entrar en combate puede tardar en aparecer un valor.

En el botón del reloj, arriba a la derecha, elige un intervalo de 1, 5, 10 o 30 minutos para el promedio.
Salir del combate o cambiar de enemigo reinicia la medición. Arrastra la ventana para moverla o la esquina
inferior derecha para cambiar su tamaño. El botón junto a la **X** la reduce al título. **F10** o el
botón redondo la vuelven a abrir.

## Tiempo restante del ciclo actual

Antes de cambiar de habilidad, mira el extremo de la barra inferior. **2,4 s · este ciclo** indica cuánto
falta para terminar el ciclo de la acción en curso, incluso si consultas otra habilidad. El tiempo viene
del juego. Se muestra en las etapas de duración conocida de Caza, Agilidad y Herboristería, entre otras.
Si el temporizador está en pausa o la duración es incierta, la cuenta atrás se oculta.

Si ya hay una estimación para la condición de parada, pasa el cursor sobre ella para leer la cuenta atrás.
La barra debe estar abierta y tener espacio al final. Tú decides cuándo cambiar de habilidad.

## Tiempo hasta que se detenga una actividad

Si configuras una condición de parada en Herrería, Artesanía, Fabricación de flechas, Creación de runas,
Artesanía de bestias, Cocina o Herboristería, empieza a trabajar. Después de unos diez segundos, al final
de la barra inferior verás cuánto falta para que se cumpla esa condición. Se usa el intervalo de medición
que elegiste en la propia barra. Pasa el cursor sobre la estimación para ver qué condición estás siguiendo.

Al producir objetos, la estimación aparece en la barra inferior si hay espacio. La ventana independiente
muestra las habilidades de combate. Si la condición no tiene descripción, abre la página de esa habilidad
una vez. Si el mod se detiene, busca `[CombatGoals] Stopped` en el registro.

## Instalación e idioma

Para Melvor Idle 2 0.11.9-alpha.6

1. Instala [Melvor Mod Loader](https://www.nexusmods.com/melvoridle2/mods/2) 0.3.2 o posterior.
2. En la biblioteca de Steam, haz clic derecho en Melvor Idle 2 y elige **Administrar → Ver archivos locales**.
3. Extrae el ZIP del mod en esa carpeta. Debe quedar en `mods\CombatGoals\CombatGoals.dll`.
4. En **Propiedades → General → Opciones de lanzamiento**, escribe `-- --qol-language=es` e inicia el juego.

Para comprobar la carga, busca `Mod loaded: CombatGoals` en el archivo `MelvorModLoader.log` junto al juego.
Para actualizar el mod, extrae el nuevo ZIP en el mismo lugar. Para volver al inglés, quita la opción de
idioma y reinicia el juego. Para desinstalarlo, elimina la carpeta `mods\CombatGoals`.

Mod de la comunidad, sin afiliación con Games by Malcs ni Jagex.
