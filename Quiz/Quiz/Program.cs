int points = 0;
Console.WriteLine("Hej och välkommen till fotbolls frågor");

//

Console.WriteLine("Vem är den bästa fotbollslaget i hela världen");
Console.WriteLine("A) Real Madrid  B) Barcelona  C) Bayern Munchen");
string answer1 = Console.ReadLine();
if (answer1 == "A") 
{
    points++;
    Console.WriteLine("Correct");
}
else
{
    Console.WriteLine("Incorrect");
}

//

Console.WriteLine("Vem är den bästa fotbollsspelaren");
Console.WriteLine("A) Messi  B) Ronaldo  C) Neymar Jr");
string answer2 = Console.ReadLine();
if (answer2 == "A")
{
    points++;
    Console.WriteLine("CORRECT");
}
else
{
    Console.WriteLine("Incorrect");
}

//

Console.WriteLine("Vilken är den bästa coachen i fotboll");
Console.WriteLine("A) Pep guardiola  B)Erik Ten Hag  C) Mourinho");
string answer3 = Console.ReadLine();
if (answer3 == "C")
{
    points++;
    Console.WriteLine("CORRECT");
}
else
{
    Console.WriteLine("Incorrect");
}

//

Console.WriteLine($"Du fick {points} poäng.");
if (points == 0) 
{
    Console.WriteLine("Du har inte samma åsikter som mig;)");
}
else if (points < 3) 
{
    Console.WriteLine("Du närmar dig mina åsikter, men inte är där än, fortsätt träna:)");
}
else
{
    Console.WriteLine("Grattis, du hade rätt på alla frågor, du är en fotbolls geni");
}

Console.WriteLine("Tryck på valfri tangent för att avsluta den här mini frågesporten");
Console.ReadLine();