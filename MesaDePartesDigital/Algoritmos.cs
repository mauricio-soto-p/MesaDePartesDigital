using System;
using System.Collections.Generic;
using System.Text;

// Contiene los algoritmos principales de la Mesa de Partes Digital.
public static class Algoritmos
{
    // Genera el código correlativo de un nuevo expediente.
    public static string GenerarCodigo(Expediente[] expedientes, int cantidad)
    {
        int mayorNumero = 0;
        string prefijo = "EXP-" + DateTime.Now.Year + "-";

        // Busca el mayor número correlativo del año actual.
        for (int i = 0; i < cantidad; i++)
        {
            if (expedientes[i] != null &&
                expedientes[i].Codigo.StartsWith(prefijo))
            {
                string numeroTexto = expedientes[i].Codigo.Substring(prefijo.Length);

                if (int.TryParse(numeroTexto, out int numero))
                {
                    if (numero > mayorNumero)
                    {
                        mayorNumero = numero;
                    }
                }
            }
        }

        // Incrementa el correlativo y genera el nuevo código.
        mayorNumero++;

        return prefijo + mayorNumero.ToString("D4");
    }

    // Verifica si existe un expediente con el mismo DNI y asunto.
    public static bool ExisteDuplicado(
        Expediente[] expedientes,
        int cantidad,
        string dni,
        string asunto)
    {
        for (int i = 0; i < cantidad; i++)
        {
            if (expedientes[i] != null &&
                expedientes[i].DNI.Equals(dni.Trim(),
                    StringComparison.OrdinalIgnoreCase) &&
                expedientes[i].Asunto.Equals(asunto.Trim(),
                    StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
        }

        return false;
    }

    // Ordena los expedientes por código utilizando inserción.
    public static void OrdenarPorCodigo(
        Expediente[] expedientes,
        int cantidad)
    {
        for (int i = 1; i < cantidad; i++)
        {
            Expediente actual = expedientes[i];
            int j = i - 1;

            // Desplaza los elementos mayores hacia la derecha.
            while (j >= 0 &&
                string.Compare(expedientes[j].Codigo,
                    actual.Codigo,
                    StringComparison.Ordinal) > 0)
            {
                expedientes[j + 1] = expedientes[j];
                j--;
            }

            // Coloca el expediente en su posición correspondiente.
            expedientes[j + 1] = actual;
        }
    }

    // Busca un expediente por código mediante búsqueda binaria.
    // El arreglo debe estar previamente ordenado por código.
    public static int BuscarBinaria(
        Expediente[] expedientes,
        int cantidad,
        string codigoBuscado)
    {
        int izquierda = 0;
        int derecha = cantidad - 1;

        while (izquierda <= derecha)
        {
            int medio = izquierda + (derecha - izquierda) / 2;

            int comparacion = string.Compare(
                expedientes[medio].Codigo,
                codigoBuscado,
                StringComparison.Ordinal);

            if (comparacion == 0)
            {
                return medio;
            }

            if (comparacion < 0)
            {
                izquierda = medio + 1;
            }
            else
            {
                derecha = medio - 1;
            }
        }

        // Devuelve -1 si el expediente no existe.
        return -1;
    }
}

