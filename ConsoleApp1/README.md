# Heroes and Villains Console App

Este proyecto es una aplicación de consola en C# que permite gestionar héroes y villanos mediante una API interna en memoria.
Permite listar, buscar, agregar y eliminar héroes o villanos, con persistencia en un archivo JSON (data.json).

La aplicación es un ejemplo de integración entre C# Minimal API y consola interactiva.

# Características

- Listar todos los héroes y villanos.

- Buscar héroes o villanos por su ID.

- Agregar nuevos héroes o villanos.

- Eliminar héroes o villanos (los IDs se reindexan automáticamente).

- Persistencia de datos en archivo JSON (Api/data.json).

- Después de realizar cualquier acción, se debe pulsar una tecla para volver al menú principal.

# Requisitos

- .NET 7 SDK o superior.
- Sistema operativo: Windows, macOS o Linux.

# Configuración inicial

1. Clonar el repositorio o descargar los archivos.

2. Abrir la terminal en la carpeta raíz del proyecto y ejecutar:

    - dotnet build
    - dotnet run --project main

# Uso de la aplicación

    Al ejecutar la consola, verás un menú interactivo:

    ==== Heroes y Villanos ====

    1. Buscar heroe/villano por id
    2. Ver lista de Heroes y Villanos
    3. Añadir Heroe/Villano
    4. Eliminar Heroe/Villano
    5. Salir

# Descripción de opciones

1. Buscar por ID
    - Ingresa el ID del héroe o villano para ver sus detalles: nombre, alias, poderes y si es héroe o villano.
    - Después de mostrar la información, pulsa cualquier tecla para volver al menú.

2. Ver lista completa
    - Muestra todos los héroes y villanos con ID, nombre, alias, poderes y tipo (héroe/villano).
    - Pulsa cualquier tecla para volver al menú principal.

3. Añadir héroe/villano
    - Solicita nombre, alias, poderes y si es héroe o villano.
    - El nuevo registro se agrega a la lista y se guarda en data.json.
    - Pulsa cualquier tecla para volver al menú.

4. Eliminar héroe/villano
    - Ingresa el ID del héroe/villano a eliminar.
    - Los IDs restantes se reindexan automáticamente y se guarda en data.json.
    - Pulsa cualquier tecla para volver al menú.

5. Salir
    -Detiene la API interna y cierra la aplicación.