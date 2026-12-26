public static class Dominoes
{
    public static bool CanChain(IEnumerable<(int, int)> dominoes)
    {



                // Pour chaque nombre, la liste des nombres auxquels il est relié
        var voisins = new Dictionary<int, List<int>>();

        foreach (var (a, b) in dominoes)
        {
            Ajouter(voisins, a, b);
            Ajouter(voisins, b, a);
        }

        // Aucun domino : la chaîne vide est valide
        if (voisins.Count == 0) return true;

        // Condition 1 : chaque nombre apparaît un nombre pair de fois
        if (voisins.Values.Any(liste => liste.Count % 2 != 0)) return false;

        // Condition 2 : depuis un nombre, peut-on atteindre tous les autres ?
        var visites = new HashSet<int>();
        var aVisiter = new Stack<int>();
        aVisiter.Push(voisins.Keys.First());

        while (aVisiter.Count > 0)
        {
            int nombre = aVisiter.Pop();
            if (!visites.Add(nombre)) continue; // déjà vu

            foreach (int voisin in voisins[nombre])
                aVisiter.Push(voisin);
        }

        return visites.Count == voisins.Count;

        throw new NotImplementedException("You need to implement this method.");
    }
        private static void Ajouter(Dictionary<int, List<int>> voisins, int de, int vers)
    {
        if (!voisins.ContainsKey(de))
            voisins[de] = new List<int>();

        voisins[de].Add(vers);
    }



    
}

