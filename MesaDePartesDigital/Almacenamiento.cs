using System;
using System.IO;

// Gestiona la lectura y escritura de expedientes en archivos.
public static class Almacenamiento
{
    // Define la cantidad máxima de expedientes que almacenaremos.
    public const int CapacidadMaxima = 1000;

    // Define la ubicación del archivo de datos.
    private static readonly string carpeta =
        Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "MesaDePartesDigital");

    // Define el nombre completo del archivo.
    private static readonly string rutaArchivo =
        Path.Combine(carpeta, "expedientes.txt");

    // Carga los expedientes guardados en el archivo.
    public static Expediente[] CargarExpedientes(
        out int cantidad,
        out string error)
    {
        // Inicializa la cantidad y el mensaje de error.
        cantidad = 0;
        error = "";

        // Crea un arreglo con la capacidad establecida.
        Expediente[] expedientes =
            new Expediente[CapacidadMaxima];

        try
        {
            // Verifica si el archivo existe.
            if (!File.Exists(rutaArchivo))
            {
                return expedientes;
            }

            // Lee todas las líneas del archivo.
            string[] lineas = File.ReadAllLines(rutaArchivo);

            // Recorre las líneas almacenadas.
            for (int i = 0; i < lineas.Length; i++)
            {
                // Evita superar la capacidad del arreglo.
                if (cantidad >= CapacidadMaxima)
                {
                    break;
                }

                // Ignora líneas vacías.
                if (string.IsNullOrWhiteSpace(lineas[i]))
                {
                    continue;
                }

                try
                {
                    // Convierte la línea en un objeto Expediente.
                    Expediente expediente =
                        Expediente.DesdeLinea(lineas[i]);

                    // Almacena el objeto en el arreglo.
                    expedientes[cantidad] = expediente;

                    // Incrementa la cantidad de registros.
                    cantidad++;
                }
                catch
                {
                    // Ignora líneas que no puedan reconstruirse.
                    continue;
                }
            }
        }
        catch (Exception ex)
        {
            // Devuelve el mensaje si ocurre un problema de lectura.
            error = "No se pudieron cargar los expedientes: "
                    + ex.Message;
        }

        return expedientes;
    }

    // Guarda los expedientes almacenados en el arreglo.
    public static bool GuardarExpedientes(
        Expediente[] expedientes,
        int cantidad,
        out string error)
    {
        // Inicializa el mensaje de error.
        error = "";

        try
        {
            // Crea la carpeta si todavía no existe.
            Directory.CreateDirectory(carpeta);

            // Prepara una lista de líneas para guardar.
            string[] lineas = new string[cantidad];

            // Convierte cada expediente en una línea de texto.
            for (int i = 0; i < cantidad; i++)
            {
                lineas[i] = expedientes[i].ConvertirALinea();
            }

            // Escribe las líneas en el archivo.
            File.WriteAllLines(rutaArchivo, lineas);

            // Indica que el guardado fue exitoso.
            return true;
        }
        catch (Exception ex)
        {
            // Devuelve el mensaje si ocurre un problema de escritura.
            error = "No se pudieron guardar los expedientes: "
                    + ex.Message;

            return false;
        }
    }
}
