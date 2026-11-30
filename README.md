# Mesa de Partes Digital

**Prototipo de escritorio para el registro, almacenamiento y consulta de expedientes.**

## Descripción del proyecto

Mesa de Partes Digital es un prototipo de aplicación de escritorio desarrollado en C# utilizando Windows Forms, como parte del curso **Fundamentos de Programación (CIIN1205P)**.

El proyecto busca representar una alternativa digital sencilla al registro manual de documentos, permitiendo registrar expedientes, validar la información ingresada, almacenar registros localmente y facilitar su búsqueda y organización.

## Objetivo

Desarrollar un prototipo funcional que permita gestionar el registro y la consulta de expedientes mediante una interfaz gráfica, aplicando fundamentos de programación, estructuras de datos, algoritmos de búsqueda y ordenamiento, validación de datos y almacenamiento de información en archivos.

## Integrantes

- García Corrales, Ángel Yair
- Obando Cipriani, David Isaac
- Soto Portillo, Mauricio Alonso
- Villanueva Alcarraz, Cristian Brandon

**Curso:** Fundamentos de Programación (CIIN1205P)  
**Docente:** Lagos Povis, Ronny Frank 
**Institución:** Universidad Privada del Norte (UPN)

## Funcionalidades

- **Registro de expedientes:** permite ingresar los datos de un ciudadano y el asunto de su solicitud.
- **Generación de códigos:** asigna códigos correlativos a los expedientes registrados.
- **Validación de datos:** verifica los campos ingresados, incluyendo DNI, nombres, correo electrónico, celular y asunto.
- **Detección de duplicados:** identifica registros duplicados según el DNI y el asunto.
- **Almacenamiento local:** guarda los expedientes en un archivo de texto.
- **Consulta de expedientes:** permite buscar registros mediante su código.
- **Ordenamiento:** organiza los expedientes por código.
- **Pruebas del sistema:** incluye pruebas de funcionamiento para los algoritmos principales.

## Tecnologías utilizadas

- **Lenguaje de programación:** C#
- **Entorno de desarrollo:** Visual Studio
- **Interfaz gráfica:** Windows Forms
- **Almacenamiento:** archivo de texto (`.txt`)
- **Control de versiones:** Git
- **Repositorio:** GitHub

## Estructura del proyecto

| Archivo | Descripción |
|---|---|
| `Program.cs` | Punto de entrada de la aplicación. |
| `Form1.cs` | Implementación de la interfaz gráfica y sus funcionalidades. |
| `Expediente.cs` | Clase que representa la estructura de un expediente. |
| `Validaciones.cs` | Funciones de validación de los datos ingresados. |
| `Algoritmos.cs` | Implementación de generación de códigos, detección de duplicados, ordenamiento y búsqueda binaria. |
| `Almacenamiento.cs` | Funciones para cargar y guardar los expedientes en archivos. |
| `Pruebas.cs` | Pruebas de funcionamiento de los algoritmos principales. |

## Almacenamiento de información

Los expedientes se almacenan localmente en un archivo de texto, utilizando un formato delimitado por el carácter `|`.

El archivo se encuentra dentro del directorio de datos locales de Windows:

```text
%LOCALAPPDATA%\MesaDePartesDigital\expedientes.txt
```

La aplicación carga los registros almacenados al iniciar, permitiendo continuar trabajando con los datos previamente registrados.

## Algoritmos implementados

- **Generación de códigos correlativos:** identifica el mayor correlativo existente para el año correspondiente y genera el siguiente código.
- **Detección de duplicados:** verifica coincidencias entre el DNI y el asunto del expediente.
- **Ordenamiento por código:** utiliza el algoritmo de ordenamiento por inserción (*Insertion Sort*).
- **Búsqueda por código:** utiliza el algoritmo de búsqueda binaria (*Binary Search*), previa organización de los registros por código.

## Ejecución del proyecto

1. Clonar o descargar el repositorio.
2. Abrir el archivo de solución `MesaDePartesDigital.slnx` desde Visual Studio.
3. Verificar que el proyecto `MesaDePartesDigital` esté seleccionado como proyecto de inicio.
4. Ejecutar la aplicación.

## Alcance

Este proyecto constituye un prototipo académico desarrollado con fines educativos. Su propósito es demostrar la aplicación de fundamentos de programación en la construcción de una aplicación de escritorio para el registro y consulta de expedientes.

No constituye un sistema institucional de mesa de partes ni cuenta con funcionalidades de despliegue, autenticación de usuarios o almacenamiento centralizado.

---

**Curso:** Fundamentos de Programación (CIIN1205P)  
**Proyecto:** Del archivador al algoritmo, un prototipo para la mesa de partes digital.
