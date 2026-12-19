# Origen de objetos

En el banco, elige un objeto. Pasa el cursor por la fila que indica dónde se encuentra (**Found in** si juegas
en inglés) para ver qué enemigos lo dejan y en qué zonas, qué recetas lo producen, en qué cofres aparece
o dónde puedes conseguirlo mediante robo, caza, misiones y compras. Cuando el dato está disponible,
verás la cantidad y la probabilidad. La otra fila (**Used in**) enumera las recetas, mejoras, compras
y animales que consumen el objeto, con la cantidad que pide cada uno.

También puedes consultar una ficha fuera del banco. Mientras esté visible la descripción de un ingrediente,
de un objeto de la tienda o de una pieza de botín, pulsa **Alt**. La ficha queda fija y puedes llevar el
cursor a cualquiera de sus filas. Para cerrarla, vuelve a pulsar **Alt**, pulsa **Esc** o haz clic fuera.

Pasa el cursor sobre una recompensa de una caja para ver su descripción delante de la ficha de la caja.
También funciona si fijas la ficha con **Alt**.

## Cómo interpretar las probabilidades

Pasa el cursor de la lista a una probabilidad. Verás cuántos intentos hacen falta para alcanzar cierta
probabilidad de conseguir el objeto al menos una vez. Por ejemplo, quizá llegues al 50 % al derrotar a
9 enemigos y al 90 % al derrotar a 30. Aun así, podrías conseguirlo tanto antes como después.
El mod cuenta enemigos derrotados, cofres abiertos o intentos con éxito, según el origen.
En la lista de fuentes, la probabilidad base por robo exitoso incluye la de obtener botín común o raro.
El chef da botín común un 15 % de las veces y la tarta de fresa ocupa un 10 % de esa tabla.
Por tanto, cada robo exitoso tiene un 1,5 % de probabilidad de dar la tarta. Para las recompensas
finales de un golpe se cuentan los golpes completados.

Las listas de botín que abre el juego en las estadísticas de un enemigo o en las recompensas de Robo
también tienen esta explicación. Si ves la probabilidad dentro de una tabla, el mod indica primero la
probabilidad efectiva por baja o intento que usó para calcular la espera. Robo incluye tus bonificaciones,
las recompensas por completar un golpe cuentan los golpes terminados y la etiqueta del objetivo muestra
tus intentos con éxito.

## Plan de producción

1. Fija con **Alt** la ficha de un objeto que se fabrique con materiales, como un lingote, una flecha o una
   poción. Pulsa **Plan de producción**.
2. Escribe cuántas unidades quieres tener **en total** en el banco y pulsa **Intro**. La cantidad inicial
   es 100. El plan descuenta lo que ya tienes.
3. Lee las filas desde las primeras materias primas hasta el producto final. Cada una muestra cuánto
   necesitas, cuánto tienes, qué falta y el tiempo estimado a tu ritmo actual. Si el banco ya cubre un
   paso, la fila queda en gris. Pulsa el mismo botón para cerrar el plan.

El resumen **Queda por conseguir** indica los tres primeros materiales que debes obtener por separado
y cuántas unidades te faltan en el banco. La tabla muestra la lista completa. El resumen también te
avisa cuando ya tienes la cantidad que pediste.

Si hay varias recetas, el plan usa la que elegiste en la habilidad. Los requisitos que te faltan figuran
bajo el paso correspondiente. Cuando una receta no produce un material, puedes ver dónde se consigue.
Para recolección y botín se usa el ritmo de la barra inferior. **Sin datos** significa que el juego no
tiene un ritmo disponible en ese momento. Los tiempos de cultivo corresponden a una parcela con cosechas
sucesivas. El ahorro de materiales, la duplicación de objetos y los pasos omitidos pueden acortar el plan.
Consultar la lista no inicia una actividad ni compra nada.

## Si no aparece la lista

Justo después de abrir el personaje, el mod puede estar leyendo los datos. Retira el cursor y vuelve a pasarlo por la fila. Un objeto sin origen puede ser de los que recibes al empezar o de los que aún no se pueden conseguir.
La ficha debe seguir visible al soltar **Alt**. Si no se fija o no abre el plan, busca `Keeping a tooltip open with Alt is switched off` o `Make is switched off` en el registro. Aún puedes consultar las filas del banco. Si no cabe la etiqueta de recuento en una ventana de botín, el mod la oculta.

## Instalación e idioma

Para Melvor Idle 2 0.11.9-alpha.6

1. Instala [Melvor Mod Loader](https://www.nexusmods.com/melvoridle2/mods/2) 0.3.2 o posterior.
2. En la biblioteca de Steam, haz clic derecho en Melvor Idle 2 y elige **Administrar → Ver archivos locales**.
3. Extrae el ZIP del mod en esa carpeta. Debe quedar en `mods\ItemSources\ItemSources.dll`.
4. En **Propiedades → General → Opciones de lanzamiento**, escribe `-- --qol-language=es` e inicia el juego.

Para comprobar la carga, busca `Mod loaded: ItemSources` en el archivo `MelvorModLoader.log` junto al juego.
Para actualizar el mod, extrae el nuevo ZIP en el mismo lugar. Para volver al inglés, quita la opción de
idioma y reinicia el juego. Para desinstalarlo, elimina la carpeta `mods\ItemSources`.

Mod de la comunidad, sin afiliación con Games by Malcs ni Jagex.
