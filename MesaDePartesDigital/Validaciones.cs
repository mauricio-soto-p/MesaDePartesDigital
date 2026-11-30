using System;
using System.Collections.Generic;
using System.Text;

// Contiene las funciones que validan los datos del expediente.
public static class Validaciones
{
    // Valida que el DNI tenga exactamente 8 dígitos.
    public static bool ValidarDNI(string dni, out string error)
    {
        error = "";

        if (string.IsNullOrWhiteSpace(dni))
        {
            error = "El DNI no puede estar vacío.";
            return false;
        }

        dni = dni.Trim();

        if (dni.Length != 8)
        {
            error = "El DNI debe contener exactamente 8 dígitos.";
            return false;
        }

        // Recorre cada carácter para verificar que sea un dígito.
        for (int i = 0; i < dni.Length; i++)
        {
            if (dni[i] < '0' || dni[i] > '9')
            {
                error = "El DNI solo debe contener números.";
                return false;
            }
        }

        return true;
    }

    // Valida que nombres y apellidos contengan letras y espacios.
    public static bool ValidarNombre(string nombre, out string error)
    {
        error = "";

        if (string.IsNullOrWhiteSpace(nombre))
        {
            error = "El campo no puede estar vacío.";
            return false;
        }

        nombre = nombre.Trim();

        // Recorre cada carácter del nombre.
        for (int i = 0; i < nombre.Length; i++)
        {
            char caracter = nombre[i];

            if (!char.IsLetter(caracter) &&
                caracter != ' ' &&
                caracter != '\'')
            {
                error = "Solo se permiten letras y espacios.";
                return false;
            }
        }

        return true;
    }

    // Valida el formato básico de un correo electrónico.
    public static bool ValidarCorreo(string correo, out string error)
    {
        error = "";

        if (string.IsNullOrWhiteSpace(correo))
        {
            error = "El correo no puede estar vacío.";
            return false;
        }

        correo = correo.Trim();

        int posicionArroba = correo.IndexOf('@');
        int posicionPunto = correo.LastIndexOf('.');

        if (posicionArroba <= 0 ||
            posicionPunto <= (posicionArroba + 1) ||
            posicionPunto >= (correo.Length - 1))
        {
            error = "Ingrese un correo electrónico válido.";
            return false;
        }

        return true;
    }

    // Valida que el celular tenga exactamente 9 dígitos.
    public static bool ValidarCelular(string celular, out string error)
    {
        error = "";

        if (string.IsNullOrWhiteSpace(celular))
        {
            error = "El celular no puede estar vacío.";
            return false;
        }

        celular = celular.Trim();

        if (celular.Length != 9)
        {
            error = "El celular debe contener exactamente 9 dígitos.";
            return false;
        }

        // Verifica que todos los caracteres sean números.
        for (int i = 0; i < celular.Length; i++)
        {
            if (celular[i] < '0' || celular[i] > '9')
            {
                error = "El celular solo debe contener números.";
                return false;
            }
        }

        return true;
    }

    // Valida que el asunto del expediente no esté vacío.
    public static bool ValidarAsunto(string asunto, out string error)
    {
        error = "";

        if (string.IsNullOrWhiteSpace(asunto))
        {
            error = "El asunto no puede estar vacío.";
            return false;
        }

        if (asunto.Trim().Length < 5)
        {
            error = "El asunto debe contener al menos 5 caracteres.";
            return false;
        }

        return true;
    }
}
