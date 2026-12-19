# Enciclopedia de objetos

Pulsa **F9** o el botón redondo con el libro, a la derecha. El juego oculta esa barra en el banco y en la
tienda, pero **F9** también funciona allí.

## Buscar y filtrar

Busca por nombre o por una palabra de la descripción del objeto. Como ambos textos vienen del juego,
escríbelos en el idioma en que aparecen. Puedes ordenar por nombre, nivel, precio de venta,
cantidad en tu poder o según el orden del juego.

Combina los filtros de tipo, ranura, estilo de combate, arma, habilidad y procedencia. Por ejemplo, elige
combate a distancia y la ranura del torso para encontrar corazas de ese estilo. Selecciona una habilidad
para inspeccionar qué produce, qué consume o qué herramientas usa. Si eliges una mazmorra, verás el botín
de sus enemigos y la recompensa por completarla.

Muestra solo los objetos que tienes, los que has descubierto alguna vez o los que aún te faltan.
**Ocultar objetos sin descubrir** los deja en la lista como **???**, sin imagen ni detalles.
Encima de los filtros aparecen tus cinco búsquedas y combinaciones recientes. Haz clic en una para recuperarla.

## Leer una ficha

En la ficha de un objeto verás las estadísticas, bonificaciones y requisitos del propio juego, además de
cuántas unidades tienes. Las listas indican qué enemigos lo dejan, dónde están, cuánto botín dan y con qué
probabilidad. También incluyen los niveles e ingredientes de las recetas, cofres, objetivos de Robo,
compras, misiones y usos del objeto. Haz clic en un ingrediente para abrir su ficha y pulsa **Volver**
para regresar. Si pasas el cursor sobre una probabilidad, verás su equivalente en bajas o intentos.
En la lista de fuentes, la probabilidad base por robo exitoso incluye la de obtener botín común o raro.
El chef da botín común un 15 % de las veces y la tarta de fresa ocupa un 10 % de esa tabla.
Por tanto, cada robo exitoso tiene un 1,5 % de probabilidad de dar la tarta. Para las recompensas
finales de un golpe se cuentan los golpes completados.

Pasa el cursor sobre un objeto que tengas en la lista o sobre un enlace de la ficha para ver cuántas
unidades hay en el banco y cuántas llevas equipadas. Si la receta exige una cantidad fija, también
verás cuántas te faltan en el banco. Las unidades equipadas quedan fuera del cálculo.

**Tienda y misiones** indica cuántas compras y misiones que usan este objeto has completado.
**Falta por conseguir** suma los costes de las compras pendientes y las entregas visibles, incluso en
misiones que aún no has iniciado. Resta una sola vez las existencias del banco. Si necesitas 30 para
compras y 20 para misiones y tienes 40 en el banco, te faltan 10.
Solo cuentan las mejoras y otros productos con límite de compra. Quedan fuera las mejoras del banco,
las tareas ocultas y los objetivos que solo piden obtener el objeto. Las entregas ya hechas dejan de
contar aunque la misión siga abierta.

En los cofres y otros objetos que se pueden abrir, pasa el cursor sobre una posible recompensa para ver
su ficha delante de la enciclopedia. Si cambia la cantidad que tienes, puedes seguir leyendo donde estabas.

En el equipo de combate, **Ver estadísticas del objeto** abre la comparación del juego con la pieza que
llevas puesta. Puedes comparar objetos que aún no tienes. Usa **Tab** para consultar otros conjuntos.
Mientras se ve la comparación, la enciclopedia se aparta. Cierra la comparación o pulsa **F9** para volver.
El equipo que llevas se conserva.

Arrastra un espacio vacío de la ventana para moverla y la esquina inferior derecha para cambiar su tamaño.
El botón junto a la **X** la reduce al título. Para abrirla de nuevo, usa el mismo botón o **F9**.
La posición, el tamaño y los filtros se guardan en `settings.json`.

## Si no encuentras un objeto

Pulsa **Restablecer** para quitar la búsqueda y los filtros. La lista omite los objetos que el propio juego excluye de su registro de progreso. El estilo de combate de un arma viene de sus posturas, y el de la munición, del arma que la dispara. Para las demás piezas se consultan los requisitos de nivel, las bonificaciones de precisión y las penalizaciones.
Las fuentes de los objetos pueden tardar un momento en aparecer. Si falta el botón redondo, usa **F9**. Si ves una ficha sencilla o falta el botón para comparar estadísticas, busca `[ItemEncyclopedia]` en el registro.

## Instalación e idioma

Para Melvor Idle 2 0.11.9-alpha.6

1. Instala [Melvor Mod Loader](https://www.nexusmods.com/melvoridle2/mods/2) 0.3.2 o posterior.
2. En la biblioteca de Steam, haz clic derecho en Melvor Idle 2 y elige **Administrar → Ver archivos locales**.
3. Extrae el ZIP del mod en esa carpeta. Debe quedar en `mods\ItemEncyclopedia\ItemEncyclopedia.dll`.
4. En **Propiedades → General → Opciones de lanzamiento**, escribe `-- --qol-language=es` e inicia el juego.

Para comprobar la carga, busca `Mod loaded: ItemEncyclopedia` en el archivo `MelvorModLoader.log` junto al juego.
Para actualizar el mod, extrae el nuevo ZIP en el mismo lugar. Para volver al inglés, quita la opción de
idioma y reinicia el juego. Para desinstalarlo, elimina la carpeta `mods\ItemEncyclopedia`.

Mod de la comunidad, sin afiliación con Games by Malcs ni Jagex.
