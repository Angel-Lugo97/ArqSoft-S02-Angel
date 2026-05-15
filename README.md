# Viborita Neón - Aplicación de Consola en C#

Este proyecto es una aplicación de consola desarrollada con **C# y .NET 8** diseñada para jugar a la clásica **Viborita / Snake**. El programa fue adaptado para ejecutarse correctamente en **JetBrains Rider sobre Arch Linux**, manteniendo la lógica original del juego, pero con una estructura más clara y una presentación visual diferente.

La intención principal del proyecto fue conservar la mecánica de programación de la viborita, pero reorganizar el código, cambiar nombres de clases, mejorar la compatibilidad fuera de macOS y modificar la apariencia del juego con una temática de consola tipo **neón arcade**.

---

## 👤 Datos del Estudiante

| Campo | Información |
| :--- | :--- |
| **Nombre** | Angel Abraham Lugo Saenz |
| **Matrícula** | SW2409052 |
| **Universidad** | Tecnologico de software |
| **Profesor** | Jorge Javier Pedroza Romero |
| **Materia** | Arquitectura de software |
| **Tarea** | Juego de la Viborita en C# |

---

## 📝 Descripción General

La aplicación consiste en un juego de consola donde el jugador controla una viborita que se mueve dentro de un tablero. El objetivo es comer la fruta que aparece en posiciones aleatorias, sumar puntos y hacer crecer el cuerpo de la viborita sin chocar contra las paredes ni contra ella misma.

### 🎮 Temática: Viborita Neón Arcade

El diseño visual utiliza elementos diferentes al proyecto original:

* **Colores:** verde para el cuerpo, blanco para la cabeza, magenta para la fruta y cian para los bordes.
* **Estilo visual:** símbolos Unicode para dar una apariencia más llamativa dentro de la terminal.
* **Interactividad:** controles con flechas o teclas WASD, lectura continua del teclado y salida con la tecla Q.
* **Compatibilidad:** proyecto ajustado a .NET 8 para facilitar su ejecución en Arch Linux y Rider.

---

## 🚀 Tecnologías Utilizadas

* **Lenguaje:** C#
* **Framework:** .NET 8
* **Tipo de proyecto:** Aplicación de consola
* **IDE recomendado:** JetBrains Rider
* **Sistema compatible:** Arch Linux
* **Herramientas:** .NET SDK, Git, GitHub

---

## 📂 Estructura del Proyecto

```text
Viborita_Linux_Rider/
├── Program.cs                  # Punto de entrada de la aplicación
├── JuegoViborita.cs             # Controla el ciclo principal del juego
├── MotorSerpiente.cs            # Reglas, movimiento, puntos y colisiones
├── VistaViboritaNeon.cs         # Dibujo del tablero y colores en consola
├── ConfiguracionTablero.cs      # Tamaño, velocidad y puntaje del juego
├── Coordenada.cs                # Representa posiciones dentro del tablero
├── Direccion.cs                 # Enum con las direcciones de movimiento
├── IEstadoViborita.cs           # Contrato para exponer el estado del juego
├── ViboritaArcade.csproj        # Archivo de proyecto .NET
├── ViboritaArcade.sln           # Solución para abrir en Rider
└── README.md                    # Documentación del proyecto
```

---

## ⚙️ Funcionalidades

**Movimiento de la Viborita:** permite mover la viborita con flechas del teclado o con WASD.

**Comida Aleatoria:** la fruta aparece en posiciones libres del tablero.

**Sistema de Puntos:** cada fruta consumida suma 10 puntos.

**Crecimiento del Cuerpo:** la viborita aumenta su tamaño cada vez que come.

**Detección de Colisiones:** el juego termina si la viborita toca una pared o su propio cuerpo.

**Salida Manual:** el jugador puede presionar Q para salir de la partida.

**Diseño Diferente:** se cambiaron colores y caracteres para que la ejecución se vea distinta al programa original.

---

## ❓ ¿De qué trata?

El proyecto trata de una versión en consola del juego Viborita. El jugador controla una serpiente dentro de un tablero, busca la fruta, acumula puntos y evita chocar. La lógica principal se basa en actualizar la posición de la cabeza, mover el cuerpo, detectar si comió fruta y validar si ocurrió una colisión.

---

## 🧩 ¿Qué hicimos?

Se modificó el programa para que no conservara exactamente la misma estructura del código original, pero manteniendo la lógica principal de la viborita. Entre los cambios realizados se encuentran:

* Adaptación del proyecto para correr en **Arch Linux** con **JetBrains Rider**.
* Cambio de **.NET 10** a **.NET 8**, una versión más estable y común para compilar localmente.
* Reemplazo de la solución `.slnx` por una solución tradicional `.sln`.
* Reorganización de clases para separar configuración, motor, vista y ciclo del juego.
* Cambio de nombres internos para que el código no se vea igual al original.
* Cambio visual de la viborita usando colores y símbolos diferentes.
* Ajuste de velocidad para que el movimiento sea más lento y cómodo al jugar.
* Mejora en el manejo de consola para evitar problemas con terminales integradas.
* Actualización completa del README con información académica, uso, funcionamiento y cláusula de IA.

---

## ▶️ ¿Cómo funciona?

1. El programa inicia directamente la partida de Viborita.
2. Se crea un tablero con ancho, alto, velocidad y puntaje configurables.
3. La viborita comienza en el centro del tablero con tres segmentos.
4. El jugador cambia la dirección usando flechas o WASD.
5. En cada turno, la cabeza avanza una posición.
6. Si la cabeza llega a la fruta, el jugador suma puntos y la viborita crece.
7. Si no come, el cuerpo avanza manteniendo su tamaño.
8. Si la viborita choca contra una pared o contra su cuerpo, la partida termina.
9. El jugador puede salir manualmente presionando Q.
10. Al finalizar, se muestra un mensaje con el resultado de la partida.

---

# 🛠️ Comandos de Uso

## Desarrollo con .NET

```bash
# Restaurar dependencias
dotnet restore

# Compilar proyecto
dotnet build

# Ejecutar la aplicación
dotnet run
```

## Gestión con Git

```bash
# Inicializar y preparar archivos
git init
git add .

# Crear commit
git commit -m "Proyecto juego de la viborita en C#"

# Subir a GitHub
git remote add origin URL_DEL_REPOSITORIO
git push -u origin main
```

---

## 🖥️ Uso en JetBrains Rider

1. Abre JetBrains Rider.
2. Selecciona **Open**.
3. Abre el archivo `ViboritaArcade.sln`.
4. Espera a que Rider restaure el proyecto.
5. Ejecuta el proyecto desde el botón **Run**.

---

## 📸 Evidencias de Ejecución

En esta sección se muestran capturas del proyecto ejecutándose correctamente en **JetBrains Rider sobre Arch Linux**. Las imágenes sirven como evidencia de compilación, visualización del README y ejecución del juego de la viborita con la apariencia modificada.

### ✅ Proyecto abierto en Rider y README del proyecto

![Proyecto abierto en Rider y documentación del proyecto](assets/evidencias/01-vista-general-rider.png)

### 🎮 Partida en progreso

![Partida de la viborita en progreso](assets/evidencias/02-partida-en-progreso.png)

### 🏁 Fin de partida en la consola

![Finalización de la partida de la viborita](assets/evidencias/03-fin-de-partida.png)

---

## 🐧 Requisitos en Arch Linux

Instala el SDK de .NET 8:

```bash
sudo pacman -S dotnet-sdk-8.0
```

Verifica la instalación:

```bash
dotnet --version
```

---

## 🖌️ Personalización y Diseño

### Colores de la Viborita

La vista `VistaViboritaNeon.cs` cambia la presentación del juego mediante colores de consola:

```csharp
Console.ForegroundColor = ConsoleColor.Green;
Console.Write("■");

Console.ForegroundColor = ConsoleColor.Magenta;
Console.Write("◆");
```

### Configuración del Tablero

El tamaño, velocidad y puntos se definen desde `Program.cs`:

```csharp
var configuracion = new ConfiguracionTablero(
    ancho: 32,
    alto: 16,
    velocidadMilisegundos: 160,
    puntosPorFruta: 10);
```

### Separación de Responsabilidades

El motor no dibuja directamente en consola. La lógica se mantiene en `MotorSerpiente.cs`, mientras que la parte visual se trabaja en `VistaViboritaNeon.cs`.

---

## 📈 Mejoras Futuras

[ ] Agregar niveles de dificultad.

[ ] Guardar puntuaciones máximas.

[ ] Permitir elegir tamaño del tablero desde un menú.

[ ] Agregar obstáculos dentro del mapa.

[ ] Crear una versión con interfaz gráfica.

---

## 🏁 Conclusión

Este proyecto representa la adaptación de un juego clásico de consola aplicando organización de código y separación de responsabilidades. Se mantuvo la lógica principal de la viborita, pero se modificó la estructura y la presentación visual para que el resultado fuera diferente al programa original y compatible con un entorno Linux usando JetBrains Rider.

---

# Clausula de IA

```text
Yo Angel Abraham Lugo Saenz declaro que utilice IA,
para realizar mi README y en la implementacion de colores en la terminal del juego de la viborita.
```

**Nota:** Este README fue elaborado con apoyo de una IA a partir de la información proporcionada por Angel Abraham Lugo Saenz.
