class Kategorie
{
    public string Name;

    public Kategorie(string name)
    {
        Name = name;
    }

    public Kategorie()
    {
        Name = "Allgemein";
    }
}

class Aufgabe
{

}

class ToDoListe
{
    List<Aufgabe> Liste = new List<Aufgabe>();

    public void AddAufgabe(Aufgabe NeueAufgabe)
    {
        Liste.Add(NeueAufgabe);
    }

    public void RemoveAufgabe(Aufgabe AlteAufgabe)
    {
        Liste.Remove(AlteAufgabe);
    }

    public void GetAufgaben(List<Aufgabe> Liste)
    {
        if (Liste.Count > 0)
        {
            Console.WriteLine("Derzeit sind keine ToDos vorhanden!");
        }

        Console.WriteLine("Deine ToDo-Liste:");
        foreach (Aufgabe EineAufgabe in Liste)
        {
            Console.WriteLine($"- {EineAufgabe}");
        }
    }

    class Programm
    {
        static void Main(string[] Args)
        {
            Console.WriteLine("NOTHING");
        }
    }
}
