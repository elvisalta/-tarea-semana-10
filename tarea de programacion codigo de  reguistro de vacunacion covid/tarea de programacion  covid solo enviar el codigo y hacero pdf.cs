using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main(string[] args)
    {
        // =========================
        // 1. Crear 500 ciudadanos
        // =========================
        HashSet<string> ciudadanos = new HashSet<string>();

        for (int i = 1; i <= 500; i++)
        {
            ciudadanos.Add("Ciudadano " + i);
        }

        // =========================
        // 2. Crear 75 vacunados Pfizer
        // =========================
        HashSet<string> pfizer = new HashSet<string>();

        for (int i = 1; i <= 75; i++)
        {
            pfizer.Add("Ciudadano " + i);
        }

        // =========================
        // 3. Crear 75 vacunados AstraZeneca
        // =========================
        HashSet<string> astraZeneca = new HashSet<string>();

        for (int i = 51; i <= 125; i++)
        {
            astraZeneca.Add("Ciudadano " + i);
        }

        // =========================
        // OPERACIONES DE CONJUNTOS
        // =========================

        // Unión (Pfizer ∪ AstraZeneca) → Vacunados con al menos una dosis
        HashSet<string> vacunados = new HashSet<string>(pfizer);
        vacunados.UnionWith(astraZeneca);

        // Intersección (Pfizer ∩ AstraZeneca) → Ambas dosis
        HashSet<string> ambasDosis = new HashSet<string>(pfizer);
        ambasDosis.IntersectWith(astraZeneca);

        // Solo Pfizer (Pfizer - AstraZeneca)
        HashSet<string> soloPfizer = new HashSet<string>(pfizer);
        soloPfizer.ExceptWith(astraZeneca);

        // Solo AstraZeneca (AstraZeneca - Pfizer)
        HashSet<string> soloAstra = new HashSet<string>(astraZeneca);
        soloAstra.ExceptWith(pfizer);

        // No vacunados (Ciudadanos - Vacunados)
        HashSet<string> noVacunados = new HashSet<string>(ciudadanos);
        noVacunados.ExceptWith(vacunados);

        // =========================
        // RESULTADOS
        // =========================

        Console.WriteLine("TOTAL CIUDADANOS: " + ciudadanos.Count);
        Console.WriteLine("VACUNADOS (al menos una dosis): " + vacunados.Count);
        Console.WriteLine("AMBAS DOSIS: " + ambasDosis.Count);
        Console.WriteLine("SOLO PFIZER: " + soloPfizer.Count);
        Console.WriteLine("SOLO ASTRAZENECA: " + soloAstra.Count);
        Console.WriteLine("NO VACUNADOS: " + noVacunados.Count);

        Console.ReadLine();
    }
}
