using Nada_Kenneth2;

var person = new Nada();
var Kenneth = new MeMeMe();


Run();
void Run()
{
    Console.WriteLine("Velkommen til min personlige presentasjonsapp!");
    Console.WriteLine("Velg et alternativ:");
    Console.WriteLine("1. Presentasjon av Nada");
    Console.WriteLine("2. Presentasjon av Kenneth");

    var menuChoice = Console.ReadLine();
    switch (menuChoice)
    {
        case "1":
            person.main();
            break;
        case "2":
            Kenneth.Me();
            break;
        default: 
            Console.WriteLine("Ugyldig valg. Vennligst velg 1 eller 2.");
            Run();
            break;
    }
}