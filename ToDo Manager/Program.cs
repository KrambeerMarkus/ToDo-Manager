using System;

class kategorie
{
    public string Name;
}

class Aufgabe
{
    
    public string Titel;
    public string Beschreibung;
    public int Prioriteat;
    public DateTime Deadline;
    public bool Erledigt;
    public kategorie Kategorie;


    public Aufgabe()
    {
        Titel = string.Empty;
        Beschreibung = string.Empty;
        Prioriteat = 0;
        Deadline = DateTime.MinValue;
        Erledigt = false;
        Kategorie = new kategorie();
    }

    public Aufgabe(string titel, string beschreibung, int prioriteat, DateTime deadline, bool erledigt, kategorie kategorie)
    {
        Titel = titel;
        Beschreibung = beschreibung;
        Prioriteat = prioriteat;
        Deadline = deadline;
        Erledigt = erledigt;
        Kategorie = kategorie;

    }

    public void MarkiereErledigt()
    {
        this.Erledigt = true;
    }

    public override string ToString()
    {
        return $"Titel: {Titel}\nBeschreibung: {Beschreibung}\nPriorität: {Prioriteat}\nDeadline: {Deadline}\nErledigt: {Erledigt}\nKategorie: {Kategorie.Name}";
    }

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
}
    class Programm
    {
        static void Main(string[] Args)
        {
            kategorie Essen = new kategorie();
            Essen.Name = "Essen";




            Aufgabe Einkaufen = new Aufgabe(
                "Caffee",
                "Muss zu Aldi",
                1,
                new DateTime(2026, 3, 12),
                false,
                Essen
            );

            Einkaufen.MarkiereErledigt();


            Console.WriteLine(Einkaufen);

        }
    }
