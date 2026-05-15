# Ahorcado - Aplicación de Consola en C#

Este proyecto es una aplicación de consola desarrollada con **C# y .NET 8** diseñada para jugar al clásico **Ahorcado / Hangman**. El programa permite seleccionar categorías relacionadas con arquitectura de software, programación orientada a objetos y el ecosistema .NET, manteniendo una lógica sencilla, modular y compatible con **JetBrains Rider en Arch Linux**.

La intención principal del proyecto fue conservar la funcionalidad del juego original, pero reorganizar y adaptar el código para que tuviera una presentación diferente, mejor estructura y mejor compatibilidad fuera de macOS.

---

## 👤 Datos del Estudiante

| Campo | Información |
| :--- | :--- |
| **Nombre** | Angel Abraham Lugo Saenz |
| **Matrícula** | SW2409052 |
| **Universidad** | Tecnologico de software |
| **Profesor** | Jorge Javier Pedroza Romero |
| **Materia** | Arquitectura de software |
| **Tarea** | Juego del Ahorcado en C# |

---

## 📝 Descripción General

La aplicación consiste en un juego de consola donde el usuario debe adivinar una palabra secreta letra por letra antes de quedarse sin oportunidades. Cada palabra pertenece a una categoría temática y el jugador puede ver su progreso, las letras utilizadas, los intentos restantes y una representación visual del ahorcado.

### 🎯 Temática: Ahorcado / Hangman académico

El proyecto se enfoca en palabras relacionadas con la materia de arquitectura de software y programación:

* **Arquitectura:** conceptos como componentes, dependencias y acoplamiento.
* **POO:** términos como herencia, abstracción y polimorfismo.
* **.NET:** conceptos como interfaz, namespace, ensamblado y middleware.
* **Interactividad:** entrada por teclado, mensajes de validación y opción para jugar otra partida.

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
Ahorcado_Linux_Rider/
├── Program.cs                 # Flujo principal de ejecución
├── PartidaAhorcado.cs          # Reglas y estado de la partida
├── VistaConsola.cs             # Interfaz de usuario por consola
├── IProveedorPalabras.cs       # Contrato para obtener palabras
├── BancoPalabrasTematico.cs    # Banco de palabras por categoría
├── Ahorcado.csproj             # Archivo de proyecto .NET
├── Ahorcado.sln                # Solución para abrir en Rider
└── README.md                   # Documentación del proyecto
```

---

## ⚙️ Funcionalidades

**Selección de Categoría:** permite elegir entre Arquitectura, POO y .NET.

**Juego Interactivo:** el usuario escribe letras para intentar descubrir la palabra secreta.

**Control de Intentos:** el jugador cuenta con seis oportunidades antes de perder.

**Letras Usadas:** muestra las letras que ya fueron capturadas para evitar repeticiones.

**Pista Automática:** cuando quedan pocos intentos, el programa muestra la primera letra de la palabra.

**Reinicio de Partida:** al finalizar, permite jugar otra vez sin cerrar la aplicación.

---

## ❓ ¿De qué trata?

El proyecto trata de una versión en consola del juego Ahorcado. El jugador debe adivinar una palabra oculta antes de agotar sus intentos. La dinámica es simple: se muestra la palabra con guiones bajos, se capturan letras desde el teclado y el programa actualiza el avance según los aciertos o errores.

---

## 🧩 ¿Qué hicimos?

Se modificó el programa para que no conservara exactamente la misma estructura del código original, pero manteniendo la lógica principal del juego. Entre los cambios realizados se encuentran:

* Reorganización de clases y nombres para una estructura más clara.
* Separación entre lógica del juego, banco de palabras e interfaz de consola.
* Adaptación del proyecto para ejecutarse en **Arch Linux** con **JetBrains Rider**.
* Cambio a **.NET 8**, una versión estable y compatible.
* Mejora en la validación de entradas para evitar errores si el usuario presiona Enter sin escribir una letra.
* Actualización del README con información académica, instrucciones y cláusula de IA.

---

## ▶️ ¿Cómo funciona?

1. El programa inicia y muestra un menú de categorías.
2. El jugador selecciona una categoría.
3. El sistema elige una palabra aleatoria de esa categoría.
4. La palabra se muestra oculta con guiones bajos.
5. El usuario introduce letras desde la consola.
6. Si la letra está en la palabra, se revela en su posición correspondiente.
7. Si la letra no está, se descuenta una oportunidad.
8. Si quedan tres o menos intentos, se muestra una pista.
9. El jugador gana si completa la palabra antes de quedarse sin intentos.
10. El jugador pierde si sus oportunidades llegan a cero.
11. Al final puede decidir si quiere jugar otra partida.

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
git commit -m "Proyecto juego del ahorcado en C#"

# Subir a GitHub
git remote add origin URL_DEL_REPOSITORIO
git push -u origin main
```

---

## 🖥️ Uso en JetBrains Rider

1. Abre JetBrains Rider.
2. Selecciona **Open**.
3. Abre el archivo `Ahorcado.sln`.
4. Espera a que Rider restaure el proyecto.
5. Ejecuta el proyecto desde el botón **Run**.


---

## 📸 Evidencias de Ejecución

En esta sección se muestran capturas del proyecto corriendo correctamente en **JetBrains Rider sobre Arch Linux**. Las imágenes sirven como evidencia de compilación, selección de categoría y ejecución del juego del Ahorcado desde la consola integrada del IDE.

### ✅ Proyecto compilado y menú principal

![Compilación correcta y menú de categorías](assets/evidencias/01-compilacion-menu.png)

### 🎮 Inicio de la partida

![Inicio del juego del Ahorcado](assets/evidencias/02-inicio-partida.png)

### ⌨️ Partida en progreso

![Partida en progreso con letras ingresadas](assets/evidencias/03-partida-en-progreso.png)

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

### Manejo de Categorías

Las palabras se encuentran organizadas por categoría dentro de `BancoPalabrasTematico.cs`:

```csharp
["arquitectura"] =
[
    "arquitectura",
    "componente",
    "descomposicion",
    "dependencia",
    "acoplamiento"
]
```

### Validación de Entrada

El programa valida que el usuario escriba al menos un carácter y que ese carácter sea una letra:

```csharp
if (texto is { Length: > 0 } && char.IsLetter(texto[0]))
    return char.ToLowerInvariant(texto[0]);
```

---

## 📈 Mejoras Futuras

[ ] Agregar niveles de dificultad.

[ ] Guardar puntuaciones por jugador.

[ ] Permitir agregar palabras desde un archivo externo.

[ ] Crear una versión con interfaz gráfica.

[ ] Añadir soporte para palabras con acentos.

---

## 🏁 Conclusión

Este proyecto representa la aplicación de principios básicos de arquitectura de software en un programa de consola. Se separaron responsabilidades, se mantuvo la lógica del juego y se adaptó el proyecto para ejecutarse correctamente en un entorno Linux con JetBrains Rider.

---

# Clausula de IA

```text
Yo Angel Abraham Lugo Saenz declaro que utilice IA,
para realizar mi README.
```

**Nota:** Este README fue elaborado con apoyo de una IA a partir de la información proporcionada por Angel Abraham Lugo Saenz.
