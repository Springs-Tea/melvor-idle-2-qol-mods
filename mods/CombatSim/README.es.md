# Simulador de combate

¿Cuánta comida gastarías en una mazmorra? ¿Subirías más rápido con otra arma? Al pulsar **Simular**,
el simulador usa las herramientas de guardado del juego para copiar en memoria el personaje que tienes
abierto. Cada combate parte de esa copia. El simulador no lee ni escribe archivos de partida.
Puedes comparar el botín, la XP y el riesgo de morir antes de entrar en combate con tu personaje.

## Tu primera simulación

1. Abre el botón redondo con la gráfica, a la derecha. En **Combates**, abre **Zona** y marca una o
   varias zonas. Si no marcas ninguna, se incluyen todas. Cada enemigo de una zona se prueba por separado.
   Una mazmorra completa cuenta como un solo combate.
2. Elige la **Duración por combate** y los **Suministros**. Con **Ilimitados**, la copia recupera la comida,
   munición, runas y puntos de oración que gasta. Con **Del banco**, empieza con tus existencias reales.
   Si se queda sin munición o runas, el combate termina. Si se queda sin comida y muere diez veces seguidas
   sin derrotar a otro enemigo, también termina. Los resultados por hora usan el tiempo que realmente luchó.
   **Del banco** indica en los resultados qué suministro falta primero. Muestra por separado la munición
   equipada y la del banco, y compara las runas que cuesta lanzar el hechizo elegido con las que te quedan.
   Estos avisos no cambian el combate real.
3. En **Equipo**, elige un conjunto guardado. Haz clic en una ranura para probar otra pieza, aunque
   no la tengas. Puedes elegir el hechizo si el arma lo permite, y la **Postura** de ataque. Un arma a
   dos manos ocupa ambas ranuras. Si equipas una pieza en la mano secundaria, la copia se quita esa arma.
4. Pulsa **Simular**. Puedes reducir la ventana al título o cerrarla mientras trabaja. El título muestra el
   avance y, al terminar o detenerse, cuántos combates se completaron. Reabre la ventana para leer los resultados.

El simulador sigue tu equipo y tu postura. Si modificas lo que llevas puesto después de hacer una selección,
**Conservar mis cambios** mantiene las elecciones que aún sean compatibles. **Usar mi equipo actual** descarta
esas elecciones y, si estás comparando dos equipos, también cierra la comparación. Una simulación que ya
esté en marcha termina con el equipo con que empezó.

## Qué significan las cifras

Al principio ves las bajas, la XP de combate, el oro, la comida y las muertes por hora, además de la
comida por baja y la vida mínima. Haz clic en una columna para ver primero los combates más favorables.
Por ejemplo, se ordenará de más a menos XP o de menos a más muertes. Otro clic invierte el orden.

- **Columnas** permite elegir y ordenar 43 indicadores. Los ajustes **Sin supervisión**, **Ganancias**,
  **Suministros**, **Entrenamiento** y **Mazmorras** reúnen los que sirven para cada pregunta. **Restablecer**
  recupera las siete columnas iniciales. Si no caben, desplázalas hacia los lados. Una raya indica que ese
  dato no corresponde al combate o que una simulación anterior no lo registró.
- En **Detalles** verás la XP por habilidad, cada objeto de botín, lo gastado, el daño recibido, el momento
  de la primera muerte y para cuántos enemigos te alcanzaría la comida. **Seguro** exige dos cosas: que no
  hayas muerto y que el golpe más fuerte del enemigo quede por debajo del umbral de comida automática.
- Desplázate por **Consumo** y **Botín** para consultar las listas completas. Junto a la tasa por hora
  verás cuánto gastaste u obtuviste en total durante el combate simulado.
- Las tasas muestran un intervalo de confianza del 95 %. Si no moriste en una hora de prueba, el límite
  superior de la tasa de muertes puede seguir por encima de cero. Un botín raro que nunca cayó tampoco se
  refleja en la estimación. Si de ese objeto depende buena parte del oro, prueba un combate de doce horas.
- En **Cuándo terminar**, elige **Al cumplirse el tiempo** o un margen entre ±1 % y ±10 %. Con suministros
  ilimitados, el combate puede continuar después del tiempo elegido hasta alcanzar el margen o un máximo
  de 12 horas de juego. Las cifras demasiado raras y las que permanecen en cero no lo prolongan indefinidamente.
  Con suministros del banco se mide cuánto duran las existencias y esta opción queda desactivada.
- La vida mínima, la primera muerte, el golpe más fuerte, la seguridad y el mejor botín no tienen intervalo.
  Pueden depender de un solo instante. Un combate más largo da más oportunidades de perder vida. En las
  comparaciones, el texto indica cuándo el resultado se basa en las muertes o directamente en datos del juego.

### Referencia de columnas

| Columna | Qué mide |
| --- | --- |
| **Bajas** | Enemigos derrotados por hora. |
| **Tiempo/baja** | Segundos de juego por cada enemigo derrotado, incluida la espera hasta el siguiente. |
| **Muertes** | Veces que mueres por hora. |
| **Primera muerte** | Tiempo hasta tu primera muerte. Si sobreviviste, aparece «ninguna». |
| **PV mín.** | El valor más bajo de vida que alcanzaste, como porcentaje de tu vida máxima. |
| **Seguro** | Riesgo del combate según el golpe más fuerte y el umbral de comida automática. No se indica para mazmorras. |
| **Golpe máx.** | Daño máximo del enemigo según el juego, o la mayor pérdida de vida observada si fue superior. |
| **Daño recib.** | Puntos de vida perdidos por hora. |
| **Daño/baja** | Puntos de vida perdidos por cada enemigo derrotado. |
| **Curación** | Puntos de vida recuperados al comer, por hora. |
| **Comida** | Comida consumida por hora. |
| **Comida/baja** | Comida por enemigo derrotado. Cuanto menos gastes, más te durará. |
| **Runas** | Runas que consumen tus hechizos por hora. |
| **Runas/baja** | Runas que consumen tus hechizos por enemigo derrotado. |
| **Munición** | Munición consumida por hora, incluidas flechas y virotes. |
| **Mun./baja** | Munición consumida por enemigo derrotado, incluidas flechas y virotes. |
| **P. oración** | Puntos que consumen tus oraciones por hora. |
| **Pts./baja** | Puntos que consumen tus oraciones por enemigo derrotado. |
| **Costo** | Valor de venta de la comida, las runas, la munición y las pociones gastadas en una hora. Los puntos de oración no tienen precio. |
| **Oro** | Monedas obtenidas más el valor de venta del botín, por hora. |
| **Oro/baja** | Monedas y valor de venta del botín por enemigo derrotado. |
| **Monedas** | Monedas obtenidas por hora. |
| **Botín** | Valor de venta del botín que obtienes en una hora. |
| **Botín/baja** | Valor de venta de los objetos que obtienes por enemigo derrotado. |
| **Oro neto** | Oro por hora menos el valor de venta de los suministros gastados. |
| **Mejor botín** | El objeto con el precio de venta más alto entre los que obtuviste. |
| **Objetos** | Tipos de objetos obtenidos en toda la simulación. Indica cuántas ranuras del banco necesitas. |
| **XP** | Experiencia por hora de todas las habilidades de combate o de la habilidad que entrenas. |
| **XP/baja** | Experiencia de la columna XP por cada enemigo derrotado. |
| **8 columnas de habilidad** | XP por hora de Ataque, Fuerza, Defensa, Puntos de vida, Combate a distancia, Magia, Oración y Exterminio. Cada habilidad tiene su columna. |
| **Recorridos** | Veces que completas la mazmorra por hora. |
| **Tiempo/rec.** | Tiempo de juego por recorrido de mazmorra, incluidas las muertes. |
| **Muertes/rec.** | Veces que mueres en cada recorrido de mazmorra. |
| **Oro/rec.** | Monedas y valor de venta del botín por recorrido. |
| **Duración** | Tiempo de juego simulado. Si el combate terminó antes, será menor que el elegido. |
| **Simulación** | Segundos reales que tardó en calcularse este combate. |

Si no derrotaste a nadie, no se calcula el valor por baja. Si no terminaste la mazmorra, tampoco el valor por recorrido. La vida mínima aparece en dorado por debajo del 35 % y en rojo por debajo del 15 % o si moriste.

## Comparar dos equipos o elegir dónde entrenar

Marca **Comparar**. Al principio B es una copia de A. Pulsa **A** o **B** y cambia los objetos, la postura
o el hechizo de ese equipo. **Simular** prueba ambos desde el mismo punto de la partida y con las mismas
tiradas. Así es más fácil ver, por ejemplo, qué ganas al cambiar solo de casco.

La lista muestra la ventaja y el valor de cada equipo. Verde indica mejor resultado y rojo, peor. Si el
azar podría explicar la diferencia, aparece en gris. En **Detalles** verás la ventaja junto a su margen.
Cuando los combates duran tiempos distintos o solo se registraron unas pocas muertes, se usan los
intervalos de cada combate. Algunos indicadores, como el tiempo simulado, solo comparan cantidades.
Si un equipo no entrena una habilidad, su XP en esa habilidad es cero.

En **Dónde entrenar**, elige la habilidad y las zonas que te interesan. El simulador prueba cada combate
con todas las posturas del arma y te muestra la postura que más XP da en la habilidad elegida.

## Buscar una mejora

Selecciona un combate de la lista y pulsa **Buscar mejoras**. Filtra por ranura, nombre o procedencia.
Puedes probar solo lo que ya tienes o lo que dejan los enemigos de la zona. Se admiten hasta 40 objetos
por búsqueda. El simulador cambia una pieza a la vez y usa las mismas tiradas para el equipo de partida y
cada pieza. Si marcas objetos que aún no puedes usar, aparecen al final con sus requisitos, sin gastar un combate.

Ordena por columna para ver las mejoras mayores. En **Detalles** puedes consultar los otros indicadores
y dónde conseguir la pieza. También verás si obligó a cambiar de postura o dejó libre la otra mano.
**Volver a los combates** recupera la lista. **Ver mejoras** vuelve a los objetos probados. Estas pruebas
no equipan objetos en tu personaje ni quedan en el historial de simulaciones.

## Historial, tarjetas y combate real

El **Historial** conserva las diez últimas simulaciones, incluso al cerrar el juego. Abrir una muestra
los datos de entonces. En las zonas de combate, la tarjeta del enemigo muestra el resultado más reciente
con tu equipo actual, su riesgo, la XP y las muertes por hora. Si cambiaste de equipo, postura, hechizo,
comida u oraciones, la etiqueta dice **Otro equipo**. Haz clic en ella para abrir el resultado.
Puedes ocultar las etiquetas en el historial.

El botón rojo **Luchar** inicia un **combate real**. Usa el hechizo o la postura elegidos en ese resultado.
En una comparación se aplica el equipo seleccionado a la izquierda. **Equipar antes de luchar**
está desactivado al principio. Si lo marcas, encima de Luchar verás a qué conjunto pasarás, qué piezas
tomará el juego del banco y qué ranuras conservarás. El mod omite una pieza si te falta, no cumples sus
requisitos o la pieza sustituida no cabe en el banco. Dejar una ranura vacía en la simulación tampoco te
quita lo que llevas. Si algo cambia desde la vista previa, puedes revisarlo antes de entrar en combate.

En la copia se detienen la agricultura y la ganadería. Se usan la XP, las pociones y la tarea de Exterminio
del momento en que pulsas **Simular**. Si vuelves a simular más tarde, esos datos pueden haber cambiado.
Si el juego pierde fluidez durante una simulación, prueba con `Workers` en 1 o 2 en el archivo
`settings.json` del mod. Con 0, el simulador elige cuántos combates calcula a la vez, hasta cuatro.
Las simulaciones anteriores quedan en la carpeta `history` del mod.

## Si los resultados te sorprenden

- Al cancelar se conservan los combates terminados. Si no ganas XP a distancia con un arco, comprueba la postura, las flechas y el gasto de munición en Detalles.
- Si **Buscar mejoras** está desactivado, vuelve a los resultados actuales, selecciona un combate y espera a que termine la simulación en curso. Si **Luchar** deja una ranura distinta de la prevista, lee la explicación sobre el botón y las líneas de `[CombatSim]` en `MelvorModLoader.log`.
- Para borrar simulaciones anteriores, pulsa **Borrar** en el historial. En `settings.json`, `Sure` guarda el margen objetivo (0 usa la duración elegida) y `Columns` las columnas. `Workers` admite valores de 1 a 8. Con 0 se eligen automáticamente hasta cuatro combates a la vez.

## Instalación e idioma

Para Melvor Idle 2 0.11.9-alpha.6

1. Instala [Melvor Mod Loader](https://www.nexusmods.com/melvoridle2/mods/2) 0.3.2 o posterior.
2. En la biblioteca de Steam, haz clic derecho en Melvor Idle 2 y elige **Administrar → Ver archivos locales**.
3. Extrae el ZIP del mod en esa carpeta. Debe quedar en `mods\CombatSim\CombatSim.dll`.
4. En **Propiedades → General → Opciones de lanzamiento**, escribe `-- --qol-language=es` e inicia el juego.

Para comprobar la carga, busca `Mod loaded: CombatSim` en el archivo `MelvorModLoader.log` junto al juego.
Para actualizar el mod, extrae el nuevo ZIP en el mismo lugar. Para volver al inglés, quita la opción de
idioma y reinicia el juego. Para desinstalarlo, elimina la carpeta `mods\CombatSim`.

Mod de la comunidad, sin afiliación con Games by Malcs ni Jagex.
