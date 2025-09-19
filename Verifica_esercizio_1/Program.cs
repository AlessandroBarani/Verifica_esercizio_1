// See https://aka.ms/new-console-template for more information
string[] arrPiloti = new string[10]; 
Console.WriteLine("Inserisci i 10 nomi dei piloti:");
for (int i = 0; i < arrPiloti.Length; i++)
{
    Console.Write($"Pilota n°{i + 1}: ");
    arrPiloti[i] = Console.ReadLine();
}

DateTime[] oraDarrivo = new DateTime[10];
Console.WriteLine("\nInserisci l'orario d'arrivo per ogni pilota (hh:mm.ss):");
for (int i = 0; i < 10; i++)
{
    Console.Write($"Orario per {arrPiloti[i]}: ");
    oraDarrivo[i] = DateTime.Parse(Console.ReadLine());
}

int indicePrimo = 0;
for (int i = 1; i < oraDarrivo.Length; i++)
{
    if (oraDarrivo[i] < oraDarrivo[indicePrimo])
    {
        indicePrimo = i;
    }
}
Console.WriteLine($"\n Il primo classificato è {arrPiloti[indicePrimo]}  arrivo alle {oraDarrivo[indicePrimo].ToLongTimeString()}");