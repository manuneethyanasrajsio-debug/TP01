using System;

class Program
{
    static void Main()
    {
        
        int age = 25;
        string nom = "Alice";
        double taille = 1.75;
        bool estEtudiant = true;

        Console.WriteLine($"Nom : {nom}");
        Console.WriteLine($"Âge : {age}");
        Console.WriteLine($"Taille : {taille}");
        Console.WriteLine($"Est étudiant : {estEtudiant}");
        Console.WriteLine();

  
        if (age >= 18)
            Console.WriteLine("La personne est majeure");
        else
            Console.WriteLine("La personne est mineure");

        if (taille > 1.80)
            Console.WriteLine("Grand(e)");
        else if (taille > 1.60)
            Console.WriteLine("Taille moyenne");
        else
            Console.WriteLine("Petit(e)");
        Console.WriteLine();

     
        for (int i = 1; i <= 5; i++)
            Console.WriteLine($"Itération {i}");
        Console.WriteLine();

       
        int[] nombres = { 10, 25, 30, 45, 50 };

        // Avec for
        for (int i = 0; i < nombres.Length; i++)
            Console.WriteLine(nombres[i]);

        Console.WriteLine();

        foreach (int nombre in nombres)
            Console.WriteLine(nombre);
        Console.WriteLine();

       
        string[] prenoms = { "Alice", "Bob", "Charlie", "Diana", "Eve" };

        
        foreach (string prenom in prenoms)
            Console.WriteLine(prenom);
        Console.WriteLine();

        int compteur = 1;
        foreach (string prenom in prenoms)
        {
            Console.WriteLine($"{compteur}. {prenom}");
            compteur++;
        }
        Console.WriteLine();

       
        AfficherNoteLettre(95);
        AfficherNoteLettre(85);
        AfficherNoteLettre(75);
        AfficherNoteLettre(65);
        AfficherNoteLettre(55);
        Console.WriteLine();

      
        int resultat1 = Additionner(10, 20);
        int resultat2 = Additionner(5, 15);
        Console.WriteLine($"10 + 20 = {resultat1}");
        Console.WriteLine($"5 + 15 = {resultat2}");
        Console.WriteLine();

      
        AfficherMultiples(3, 5);
        Console.WriteLine();

        
        int[] tableauNotes = { 15, 18, 12, 19, 16 };
        double moyenne = CalculerMoyenne(tableauNotes);
        Console.WriteLine($"La moyenne est : {moyenne:F2}");
        Console.WriteLine();

        AfficherNiveauDiplome(10);
        AfficherNiveauDiplome(16);
        AfficherNiveauDiplome(25);
        Console.WriteLine();

      
        ExerciceComplet();
        Console.WriteLine();

        
        Console.WriteLine("Quel est ton nom ?");
        string nomUser = Console.ReadLine();

        Console.WriteLine("Quel est ton âge ?");
        int ageUser = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine("Quel est ton animal préféré ?");
        string animal = Console.ReadLine();

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"Bonjour {nomUser} ! Tu as {ageUser} ans et tu aimes les {animal}.");
        Console.ResetColor();
        Console.WriteLine();

        
        int[] nombresUser = new int[3];
        for (int i = 0; i < 3; i++)
        {
            Console.WriteLine($"Entrez le nombre {i + 1} :");
            nombresUser[i] = int.Parse(Console.ReadLine());
        }
        int somme = nombresUser[0] + nombresUser[1] + nombresUser[2];
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"La somme des 3 nombres est : {somme}");
        Console.ResetColor();
    }


    static void AfficherNoteLettre(int note)
    {
        switch (note / 10)
        {
            case 10:
            case 9:
                Console.WriteLine($"{note} → A");
                break;
            case 8:
                Console.WriteLine($"{note} → B");
                break;
            case 7:
                Console.WriteLine($"{note} → C");
                break;
            case 6:
                Console.WriteLine($"{note} → D");
                break;
            default:
                Console.WriteLine($"{note} → F");
                break;
        }
    }

    
    static int Additionner(int a, int b)
    {
        return a + b;
    }

    static void AfficherMultiples(int nombre, int limite)
    {
        for (int i = 1; i <= limite; i++)
        {
            Console.WriteLine($"{nombre} x {i} = {nombre * i}");
        }
    }


    static double CalculerMoyenne(int[] tableau)
    {
        int somme = 0;
        foreach (int val in tableau)
            somme += val;
        return (double)somme / tableau.Length;
    }

  
    static void AfficherNiveauDiplome(int age)
    {
        if (age < 10)
            Console.WriteLine($"{age} ans → École primaire");
        else if (age < 15)
            Console.WriteLine($"{age} ans → Collège");
        else if (age < 18)
            Console.WriteLine($"{age} ans → Lycée");
        else
            Console.WriteLine($"{age} ans → Université");
    }

    
    static void ExerciceComplet()
    {
        string[] prenoms = { "Alice", "Bob", "Charlie", "Diana", "Eve" };
        int[] ages = { 20, 25, 22, 28, 21 };

        for (int i = 0; i < prenoms.Length; i++)
        {
            string statut = ages[i] >= 21 ? "Adulte" : "Jeune";
            Console.WriteLine($"{prenoms[i]} - {ages[i]} ans - {statut}");
        }

        int minAge = TrouverMinimum(ages);
        Console.WriteLine($"L’âge le plus jeune est : {minAge} ans");
    }

    static int TrouverMinimum(int[] tableau)
    {
        int min = tableau[0];
        foreach (int val in tableau)
        {
            if (val < min)
                min = val;
        }
        return min;
    }
}
