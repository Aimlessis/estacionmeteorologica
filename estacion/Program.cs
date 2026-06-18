using System;

/// <summary>
/// Estación Climática — Registro y análisis de temperaturas semanales.
/// Captura 7 días, detecta extremos, calcula promedio
/// y emite alertas por frío según velocidad del viento.
/// </summary>
class EstacionClimatica
{
    // ── Constantes de validación ────────────────────────────────────────────
    const double TEMP_MIN    = -50.0;
    const double TEMP_MAX    =  50.0;
    const double UMBRAL_FRIO =   4.0;

    static readonly string[] DIAS = {
        "Lunes", "Martes", "Miércoles", "Jueves",
        "Viernes", "Sábado", "Domingo"
    };

    // Arreglo compartido entre métodos
    static readonly double[] temperaturas = new double[7];

    // ════════════════════════════════════════════════════════════════════════
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Encabezado("ESTACIÓN CLIMÁTICA — SEMANA");

        // ── 1. Captura con validación ────────────────────────────────────
        CapturarTemperaturas();

        // ── 2. Procesamiento ─────────────────────────────────────────────
        Separador("Resultados");

        ObtenerExtremos(out double min, out double max);
        Console.WriteLine($"  Temperatura mínima semanal : {min,6:F1} °C");
        Console.WriteLine($"  Temperatura máxima semanal : {max,6:F1} °C");

        double promedio = CalcularPromedio();
        Console.WriteLine($"  Promedio matemático general: {promedio,6:F2} °C");

        // ── 3. Alerta por frío ───────────────────────────────────────────
        Console.WriteLine();
        if (promedio < UMBRAL_FRIO)
        {
            Console.WriteLine($"    Promedio bajo {UMBRAL_FRIO}°C — activando protocolo de frío...\n");
            EvaluarAlertaViento();
        }
        else
        {
            Console.WriteLine("    Condiciones normales. Sin alertas activas.");
        }
        

        Console.WriteLine("\n  Presione cualquier tecla para salir...");
        Console.ReadKey();
    }

    // ════════════════════════════════════════════════════════════════════════
    // CAPTURA DE DATOS
    // ════════════════════════════════════════════════════════════════════════

    /// <summary>
    /// Solicita la temperatura promedio de cada día mediante un bucle for.
    /// Rechaza valores fuera del rango físico aceptable (-50 °C … 50 °C).
    /// </summary>
    static void CapturarTemperaturas()
    {
        Separador("Ingreso de temperaturas promedio");
        Console.WriteLine($"  Rango permitido: {TEMP_MIN} °C  a  {TEMP_MAX} °C\n");

        for (int i = 0; i < DIAS.Length; i++)
        {
            double temperatura;
            bool   valida;

            do
            {
                Console.Write($"  {DIAS[i],-11}: ");
                valida = double.TryParse(Console.ReadLine(), out temperatura);

                // Validación de rango
                if (!valida || temperatura < TEMP_MIN || temperatura > TEMP_MAX)
                {
                    Console.WriteLine(
                        $"      Temperatura inválida. " +
                        $"Ingrese un valor entre {TEMP_MIN} y {TEMP_MAX} °C.\n");
                    valida = false;   // fuerza reingreso aunque TryParse haya tenido éxito
                }

            } while (!valida);

            temperaturas[i] = temperatura;
        }
    }

    // ════════════════════════════════════════════════════════════════════════
    // MÉTODO 1 — EXTREMOS
    // ════════════════════════════════════════════════════════════════════════

    /// <summary>
    /// Recorre el arreglo una sola vez usando condicionales (if) para
    /// identificar la temperatura más baja y la más alta de la semana.
    /// </summary>
    /// <param name="minTemp">Temperatura mínima registrada.</param>
    /// <param name="maxTemp">Temperatura máxima registrada.</param>
    static void ObtenerExtremos(out double minTemp, out double maxTemp)
    {
        minTemp = temperaturas[0];
        maxTemp = temperaturas[0];

        for (int i = 1; i < temperaturas.Length; i++)
        {
            if (temperaturas[i] < minTemp)
                minTemp = temperaturas[i];

            if (temperaturas[i] > maxTemp)
                maxTemp = temperaturas[i];
        }
    }

    // ════════════════════════════════════════════════════════════════════════
    // MÉTODO 2 — PROMEDIO
    // ════════════════════════════════════════════════════════════════════════

    /// <summary>
    /// Suma las 7 temperaturas y divide entre el total de días.
    /// Retorna el promedio matemático general.
    /// </summary>
    static double CalcularPromedio()
    {
        double suma = 0;

        for (int i = 0; i < temperaturas.Length; i++)
            suma += temperaturas[i];

        return suma / temperaturas.Length;
    }

    // ════════════════════════════════════════════════════════════════════════
    // EVALUACIÓN DE ALERTA — SWITCH
    // ════════════════════════════════════════════════════════════════════════

    /// <summary>
    /// Solicita la velocidad del viento concurrente (Bajo / Alto) y emite
    /// el nivel de alerta correspondiente mediante una instrucción switch.
    /// </summary>
    static void EvaluarAlertaViento()
    {
        string entrada;
        bool   valida;

        do
        {
            Console.Write("  Velocidad del viento actual (Bajo / Alto): ");
            entrada = (Console.ReadLine() ?? "").Trim().ToLower();
            valida  = entrada == "bajo" || entrada == "alto";

            if (!valida)
                Console.WriteLine("    ✗  Opción no reconocida. Ingrese 'Bajo' o 'Alto'.\n");

        } while (!valida);

        Console.WriteLine();

        switch (entrada)
        {
            case "bajo":
                Console.WriteLine("  ┌─────────────────────────────────────────┐");
                Console.WriteLine("  │  🟡  ALERTA AMARILLA                    │");
                Console.WriteLine("  │  Temperatura fría con viento bajo.      │");
                Console.WriteLine("  │  Monitoreo preventivo recomendado.      │");
                Console.WriteLine("  └─────────────────────────────────────────┘");
                break;

            case "alto":
                Console.WriteLine("  ┌─────────────────────────────────────────┐");
                Console.WriteLine("  │  🔴  ALERTA ROJA — HELADA INMINENTE     │");
                Console.WriteLine("  │  Temperatura crítica y viento fuerte.   │");
                Console.WriteLine("  │  Ejecute protocolos de emergencia.      │");
                Console.WriteLine("  └─────────────────────────────────────────┘");
                break;
        }
    }

    // ════════════════════════════════════════════════════════════════════════
    // AUXILIARES DE FORMATO
    // ════════════════════════════════════════════════════════════════════════

    static void Encabezado(string titulo)
    {
        string linea = new string('═', titulo.Length + 4);
        Console.WriteLine($"\n  ╔{linea}╗");
        Console.WriteLine($"  ║  {titulo}  ║");
        Console.WriteLine($"  ╚{linea}╝\n");
    }

    static void Separador(string seccion)
    {
        Console.WriteLine($"\n  ── {seccion} {new string('─', Math.Max(0, 38 - seccion.Length))}");
    }
}