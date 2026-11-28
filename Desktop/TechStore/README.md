# TechStore — ADO.NET vs. Entity Framework Core

## Descripción del proyecto

TechStore es una aplicación de consola desarrollada en C# que permite gestionar productos y ventas de una tienda tecnológica. Su objetivo principal es comparar el funcionamiento y rendimiento de ADO.NET y Entity Framework Core mediante operaciones realizadas sobre bases de datos equivalentes.

## Tecnologías utilizadas

- C#
- .NET 10
- ADO.NET
- Entity Framework Core 10
- SQL Server 2025
- SQL Server Management Studio
- Visual Studio Code
- Git y GitHub

## Funcionalidades

- Listado de productos.
- Búsqueda por ID.
- Búsqueda mediante filtros.
- Registro, actualización y eliminación de productos.
- Ajuste masivo de precios.
- Reportes de ventas por categoría.
- Registro de ventas transaccionales.
- Manejo de transacciones y Rollback.
- Comparación de rendimiento entre ADO.NET y EF Core.
- Implementación de Code First y Database First.

## Estructura del proyecto

- **TechStore.Consola:** aplicación principal, repositorios, modelos, interfaces, menús y pruebas de rendimiento.
- **TechStore.DatabaseFirst:** implementación de Entity Framework mediante Database First.
- **ScriptsSQL:** scripts de creación de las bases de datos y sus registros.
- **Documentacion:** informe técnico y evidencias del proyecto.

## Requisitos de instalación

- SDK de .NET 10.
- SQL Server 2025.
- SQL Server Management Studio.
- Visual Studio Code o Visual Studio.
- Git.

## Instalación y configuración

### 1. Clonar el repositorio

```bash
git clone https://github.com/20241606/TechStore-ADO.NET-vs.-Entity-Framework-Core-Requisitos-de-finalizaci-n.git
```

### 2. Configurar las bases de datos

Abrir SQL Server Management Studio y ejecutar los siguientes archivos ubicados en la carpeta ScriptsSQL:

- TechStoreDB.sql
- TechStoreDB_EF.sql

Estos scripts contienen la estructura, los índices, las restricciones y los datos necesarios para ejecutar el sistema.

Los scripts deben ejecutarse en una instancia donde no existan previamente bases de datos con esos mismos nombres.

### 3. Configurar la conexión

Verificar las cadenas de conexión de los repositorios y del contexto de Entity Framework Core.

La configuración predeterminada utiliza un servidor local de SQL Server con autenticación de Windows.

Si se utiliza otra instancia de SQL Server, modificar el nombre del servidor en las cadenas de conexión correspondientes.

No es necesario aplicar nuevamente las migraciones de EF Core si la base de datos fue creada correctamente mediante el script suministrado.

### 4. Restaurar las dependencias

Desde la carpeta principal del repositorio:

```bash
dotnet restore TechStore.Consola
dotnet restore TechStore.DatabaseFirst
```

### 5. Compilar el proyecto

```bash
dotnet build TechStore.Consola -c Release
dotnet build TechStore.DatabaseFirst -c Release
```

### 6. Ejecutar la aplicación

```bash
dotnet run --project TechStore.Consola -c Release
```

## Menú principal

1. Operaciones con ADO.NET.
2. Operaciones con Entity Framework Core.
3. Pruebas de rendimiento.
4. Prueba de Rollback.
0. Salir.

## Bases de datos

El proyecto utiliza dos bases de datos:

| Base de datos | Tecnología |
|---|---|
| TechStoreDB | ADO.NET |
| TechStoreDB_EF | Entity Framework Core |

Ambas contienen las siguientes tablas principales:

- Categoria
- Producto
- Cliente
- Venta
- DetalleVenta

## Pruebas de rendimiento

Se realizaron siete escenarios de comparación:

1. Lectura de 1,000, 10,000 y 50,000 productos.
2. Búsqueda de productos por ID.
3. Búsqueda mediante filtros.
4. Inserción de productos.
5. Actualización masiva de precios.
6. Reportes de ventas.
7. Ventas transaccionales.

También se evaluaron las optimizaciones AsNoTracking y ExecuteUpdate de Entity Framework Core.

Las pruebas se ejecutan en modo Release y presentan los tiempos promedio en milisegundos.

## Resultados

Durante las pruebas realizadas, ADO.NET presentó menores tiempos de ejecución en la última comparación registrada. Sin embargo, las optimizaciones de Entity Framework Core permitieron reducir considerablemente las diferencias de rendimiento.

Los resultados pueden variar dependiendo del hardware, la configuración del servidor y las condiciones de ejecución.

## Documentación

El informe técnico contiene el proceso de desarrollo,
las pruebas realizadas, los resultados comparativos,
las conclusiones y las evidencias del sistema.

- [Informe técnico en PDF](Documentacion/Informe_Tecnico_TechStore.pdf)
- [Informe técnico en Word](Documentacion/Informe_Tecnico_TechStore.docx)

## Finalidad académica

Este proyecto fue desarrollado con fines académicos para comparar dos tecnologías de acceso a bases de datos en aplicaciones desarrolladas con C#.