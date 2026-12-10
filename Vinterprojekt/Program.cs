Random slump = new Random();
// Frågar vad spelaren heter
Console.Write("Vad heter du? ");
string namn = Console.ReadLine();
// Lista som sparar antal försök från alla spelomgångar
List<int> allaResultat = new List<int>();
// Håller koll på om spelare vill spela igen
bool spelaIgen = true;


// Spelet körs så länge som spelaren vill
while(spelaIgen)
{
int HemligtTal = slump.Next(1, 101);
int försök = 0;
int gissning = 0;
// Sparar spelarens gissningar
List<int> allaGissningar = new List<int>();

Console.WriteLine("Gissa talet mellan 1 och 100!");
// Fortsätts tills gissningen är korrekt    
while (gissning != HemligtTal)
{
    Console.Write("Din gissning: ");
    // Kontrollerar att spelaren skriver in ett giltigt nummer
    if(!int.TryParse(Console.ReadLine(), out gissning))
    {
        Console.WriteLine("Skriv ett nummer!");
        continue;
    }
    // Räknar antal försök
    försök++;
    allaGissningar.Add(gissning);
    // Kollar om gissningen är för hög eller låg
    if (gissning < HemligtTal)
    Console.WriteLine("För lågt!");
    else if (gissning > HemligtTal)
    Console.WriteLine("För högt!");
}

Console.WriteLine($"Rätt! Du klarade det på {försök} försök");
allaResultat.Add(försök);

Console.WriteLine("Dina gissningar var:");
foreach(int g in allaGissningar)
{
    Console.WriteLine("- " + g);
}
// Anropar metoden
VisaStatistik(allaGissningar);
Console.ReadLine();
// Ger spelaren ett betyg
if(försök <= 5)
Console.WriteLine("Betyg: Fantastiskt!");
else if(försök <= 8)
Console.WriteLine("Betyg: Bra jobbat!");
else
Console.WriteLine("Betyg: Du klarade det iallafall!");

Console.Write("Vill du köra en svårare bonusrunda?(skriv ja)");
string svar = Console.ReadLine();

if(svar == "ja")
{
    int bonusTal = slump.Next(1, 1001);
    int bonusFörsök = 0;
    int bonusGissning = 0;
    int maxFörsök = 10;

    List<int> bonusLista = new List<int>();

    Console.WriteLine("Bonusrunda! Gissa talet mellan 1 och 1000.");
    Console.WriteLine($"Du har bara {maxFörsök} försök.");

    while (bonusFörsök < maxFörsök && bonusGissning != bonusTal)
    {
        Console.Write($"Gissning {bonusFörsök + 1} av {maxFörsök}: ");
        if(!int.TryParse(Console.ReadLine(), out bonusGissning))
    {
        Console.WriteLine("Skriv ett nummer!");
        continue;
    }
        bonusFörsök++;
        bonusLista.Add(bonusGissning);

        if(bonusGissning < bonusTal)
        Console.WriteLine("För lågt!");
        else if(bonusGissning > bonusTal)
        Console.WriteLine("För högt!");
    }

    if(bonusGissning == bonusTal)
    Console.WriteLine($"Grym! Du klarade bonusrundan på {bonusFörsök} försök!");
    else
    Console.WriteLine($"Tyvärr! Talet var {bonusTal}.");
    // Sorterar gissningarna
    bonusLista.Sort();
    Console.WriteLine("Dina bonusgissningar (sorterade): " + string.Join(",", bonusLista));
    VisaStatistik(bonusLista);
}

allaResultat.Sort();
Console.WriteLine($"{namn}, ditt bästa resultat hitills: {allaResultat[0]} försök");
Console.WriteLine("Omgångar spelade: " + allaResultat.Count);

Console.Write("Spela igen? (ja/nej): ");
string igen = Console.ReadLine();
if(igen != "ja")
{
    spelaIgen = false;
}
}

// Array med slumpade meddelanden
string[] avslut = {
    "Tack för att du spelade!",
    "Kom tillbaka snart!",
    "Bra kämpat!",
    "Hoppas du hade kul!",
};
Console.WriteLine(avslut[slump.Next(avslut.Length)]);

// Metod som räknar ut statistik
static void VisaStatistik(List<int> lista)
{
    int minst = lista[0];
    int störst = lista[0];
    int summa = 0;

    foreach(int tal in lista)
    {
        if(tal < minst) minst = tal;
        if(tal > störst) störst = tal;
        summa += tal;
    }

    double snitt = (double)summa / lista.Count;
    Console.WriteLine($"Lägsta: {minst}, högsta: {störst}, snitt: {snitt:F1}");
}
Console.ReadLine();