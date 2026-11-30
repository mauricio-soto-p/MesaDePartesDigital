using System;
using System.Collections.Generic;
using System.Text;

// Representa un expediente registrado en la Mesa de Partes Digital.
public class Expediente
{
    // Atributos que almacenan la información del expediente.
    public string Codigo { get; set; }
    public string DNI { get; set; }
    public string Nombres { get; set; }
    public string Apellidos { get; set; }
    public string Correo { get; set; }
    public string Celular { get; set; }
    public string Asunto { get; set; }
    public string FechaRegistro { get; set; }

    // Constructor que permite crear un expediente con sus datos.
    public Expediente(
        string codigo,
        string dni,
        string nombres,
        string apellidos,
        string correo,
        string celular,
        string asunto,
        string fechaRegistro)
    {
        Codigo = codigo;
        DNI = dni;
        Nombres = nombres;
        Apellidos = apellidos;
        Correo = correo;
        Celular = celular;
        Asunto = asunto;
        FechaRegistro = fechaRegistro;
    }

    // Convierte los datos del expediente en una línea de texto.
    public string ConvertirALinea()
    {
        return string.Join("|",
            Codigo,
            DNI,
            Nombres,
            Apellidos,
            Correo,
            Celular,
            Asunto,
            FechaRegistro);
    }

    // Reconstruye un expediente a partir de una línea de texto.
    public static Expediente DesdeLinea(string linea)
    {
        string[] datos = linea.Split('|');

        return new Expediente(
            datos[0],
            datos[1],
            datos[2],
            datos[3],
            datos[4],
            datos[5],
            datos[6],
            datos[7]);
    }
}
