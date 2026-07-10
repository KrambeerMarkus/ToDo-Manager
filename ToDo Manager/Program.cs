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


}



class ToDoListe
{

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

    }
}