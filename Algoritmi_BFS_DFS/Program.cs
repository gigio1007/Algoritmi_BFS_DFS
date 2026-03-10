using System;
using System.Collections;
class Program
{
    // Dizionario che rappresenta il grafo (nodo = lista nodi collegati)
    static Dictionary<string, List<string>> grafo = new Dictionary<string, List<string>>();

    static void Main(string[] args)
    {
        CostruisciGrafo();

        Console.WriteLine("=== Ricerca DFS ===");
        DFS("Casa", new HashSet<string>());

        Console.WriteLine();
        Console.WriteLine("=== Ricerca BFS ===");
        BFS("Casa");
    }

    static void CostruisciGrafo()
    {
        // Inseriamo i nodi e i collegamenti (archi del grafo)
        grafo["Casa"] = new List<string> { "Parco", "Biblioteca" };
        grafo["Parco"] = new List<string> { "Bar", "Supermercato" };
        grafo["Biblioteca"] = new List<string> { "Cinema" };
        grafo["Bar"] = new List<string> { "Pizzeria" };
        grafo["Cinema"] = new List<string> { "Sushi" };
        grafo["Supermercato"] = new List<string> { "Paninoteca" };

        // Nodi finali senza altri collegamenti
        grafo["Pizzeria"] = new List<string>();
        grafo["Sushi"] = new List<string>();
        grafo["Paninoteca"] = new List<string>();
    }

    // Funzione che controlla se il nodo è un posto dove mangiare
    static bool IsPostoDoveMangiare(string nodo)
    {
        return nodo == "Pizzeria" || nodo == "Sushi" || nodo == "Paninoteca";
    }

    // DFS (ricerca in profondita)
    static bool DFS(string nodo, HashSet<string> visitati)
    {
        // Stampo il nodo visitato
        Console.WriteLine(nodo);

        if (IsPostoDoveMangiare(nodo))
        {
            Console.WriteLine($"Trovato un posto dove mangiare: {nodo}");
            return true;
        }

        visitati.Add(nodo);

        // Visito ricorsivamente tutti i nodi collegati
        foreach (var vicino in grafo[nodo])
        {
            if (!visitati.Contains(vicino))
            {
                if (DFS(vicino, visitati))
                    return true;
            }
        }

        return false;
    }

    // BFS (ricerca in ampiezza)
    static void BFS(string start)
    {
        Queue<string> coda = new Queue<string>();
        HashSet<string> visitati = new HashSet<string>();

        coda.Enqueue(start);
        visitati.Add(start);

        while (coda.Count > 0)
        {
            string nodo = coda.Dequeue(); // Estraggo il primo nodo dalla coda
            Console.WriteLine(nodo);

            if (IsPostoDoveMangiare(nodo))
            {
                Console.WriteLine($"Trovato un posto dove mangiare: {nodo}");
                return;
            }

            // Aggiungo alla coda tutti i nodi collegati non visitati
            foreach (var vicino in grafo[nodo])
            {
                if (!visitati.Contains(vicino))
                {
                    visitati.Add(vicino);
                    coda.Enqueue(vicino);
                }
            }
        }
    }
}