using System;

// Contiene pruebas básicas para los algoritmos del sistema.
public static class Pruebas
{
    // Ejecuta las pruebas principales y devuelve sus resultados.
    public static string[] EjecutarPruebas()
    {
        string[] resultados = new string[5];
        int prueba = 0;

        // ----------------------------------------
        // PRUEBA 1: Generación de código.
        // ----------------------------------------

        Expediente[] arregloCodigo = new Expediente[10];

        string codigo = Algoritmos.GenerarCodigo(arregloCodigo, 0);

        string codigoEsperado = "EXP-" + DateTime.Now.Year + "-0001";

        // Compara el código obtenido con el esperado.
        if (codigo == codigoEsperado)
        {
            resultados[prueba] = "PRUEBA 1: Generación de código - CORRECTA";
        }
        else
        {
            resultados[prueba] = "PRUEBA 1: Generación de código - INCORRECTA";
        }

        prueba++;

        // ----------------------------------------
        // PRUEBA 2: Detección de duplicados.
        // ----------------------------------------

        Expediente[] arregloDuplicados = new Expediente[10];

        arregloDuplicados[0] = new Expediente(
            "EXP-2026-0001",
            "12345678",
            "Juan",
            "Perez",
            "juan@email.com",
            "987654321",
            "Solicitud de licencia",
            "30/11/2026");

        bool duplicado = Algoritmos.ExisteDuplicado(
            arregloDuplicados,
            1,
            "12345678",
            "Solicitud de licencia");

        // Comprueba si el expediente fue identificado como duplicado.
        if (duplicado == true)
        {
            resultados[prueba] = "PRUEBA 2: Detección de duplicados - CORRECTA";
        }
        else
        {
            resultados[prueba] = "PRUEBA 2: Detección de duplicados - INCORRECTA";
        }

        prueba++;

        // ----------------------------------------
        // PRUEBA 3: Ordenamiento por inserción.
        // ----------------------------------------

        Expediente[] arregloOrdenamiento = new Expediente[10];

        arregloOrdenamiento[0] = CrearExpediente("0003");
        arregloOrdenamiento[1] = CrearExpediente("0001");
        arregloOrdenamiento[2] = CrearExpediente("0002");

        // Ordena los tres expedientes.
        Algoritmos.OrdenarPorCodigo(arregloOrdenamiento, 3);

        // Verifica que los códigos estén en el orden esperado.
        bool ordenado = false;

        if (arregloOrdenamiento[0].Codigo.EndsWith("0001") &&
            arregloOrdenamiento[1].Codigo.EndsWith("0002") &&
            arregloOrdenamiento[2].Codigo.EndsWith("0003"))
        {
            ordenado = true;
        }

        if (ordenado == true)
        {
            resultados[prueba] = "PRUEBA 3: Ordenamiento - CORRECTO";
        }
        else
        {
            resultados[prueba] = "PRUEBA 3: Ordenamiento - INCORRECTO";
        }

        prueba++;

        // ----------------------------------------
        // PRUEBA 4: Búsqueda binaria.
        // ----------------------------------------

        // Busca un código que sí existe en el arreglo.
        string codigoBuscado = arregloOrdenamiento[1].Codigo;

        int posicion = Algoritmos.BuscarBinaria(
            arregloOrdenamiento,
            3,
            codigoBuscado);

        // Verifica si el código fue encontrado.
        if (posicion != -1)
        {
            resultados[prueba] = "PRUEBA 4: Búsqueda binaria - CORRECTA";
        }
        else
        {
            resultados[prueba] = "PRUEBA 4: Búsqueda binaria - INCORRECTA";
        }

        prueba++;

        // ----------------------------------------
        // PRUEBA 5: Búsqueda de código inexistente.
        // ----------------------------------------

        string codigoInexistente =
            "EXP-" + DateTime.Now.Year + "-9999";

        int resultadoBusqueda = Algoritmos.BuscarBinaria(
            arregloOrdenamiento,
            3,
            codigoInexistente);

        // Comprueba que la búsqueda no encuentre el código.
        if (resultadoBusqueda == -1)
        {
            resultados[prueba] = "PRUEBA 5: Código inexistente - CORRECTA";
        }
        else
        {
            resultados[prueba] = "PRUEBA 5: Código inexistente - INCORRECTA";
        }

        prueba++;

        return resultados;
    }

    // Crea un expediente de prueba con un correlativo determinado.
    private static Expediente CrearExpediente(string correlativo)
    {
        return new Expediente(
            "EXP-" + DateTime.Now.Year + "-" + correlativo,
            "12345678",
            "Prueba",
            "Usuario",
            "prueba@email.com",
            "987654321",
            "Asunto de prueba",
            DateTime.Now.ToString("dd/MM/yyyy"));
    }
}
