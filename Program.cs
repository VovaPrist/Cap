/*
Variabler, string
Readline, writeline
if-satser, jämförelser med ==, !=, <, >, <=, >=
*/

// string name = "Bowler";
// int hitpoints = 100 + 50 * 2;
// hitpoints += 100;
// hitpoints /= 9;

// Console.WriteLine(hitpoints);
// if (hitpoints < 200)
// {
//     Console.WriteLine("Skadad");
// }
// Console.ReadLine();
string correct;
string editorMode;
int score = 0;
int i = 0;
string[] q = new string[5];
string[] qa = new string[5];
string[] qb = new string[5];
string[] qc = new string[5];
string[] answers = new string[5];
int[] scoresA = new int[5];
int[] scoresB = new int[5];
int[] scoresC = new int[5];

q[0] = "Fastest man alive?";
q[1] = "Largest planet in our solar system?";
q[2] = "Capital of Australia?";
q[3] = "Who painted the Mona Lisa?";
q[4] = "What is the hardest natural substance on Earth?";

qa[0] = "David Goggins";
qa[1] = "Saturn";
qa[2] = "Canberra";
qa[3] = "Raphael";
qa[4] = "Obsidian";

qb[0] = "Ussain Bolt";
qb[1] = "Neptune";
qb[2] = "Sydney";
qb[3] = "Michelangelo";
qb[4] = "Diamond";

qc[0] = "The Flash";
qc[1] = "Jupiter";
qc[2] = "Melbourne";
qc[3] = "Leonardo da Vinci";
qc[4] = "Quartz";


scoresA[0] = 0;
scoresA[1] = 0;
scoresA[2] = 1;
scoresA[3] = 0;
scoresA[4] = 0;

scoresB[0] = 1;
scoresB[1] = 0;
scoresB[2] = 0;
scoresB[3] = 0;
scoresB[4] = 1;

scoresC[0] = 0;
scoresC[1] = 1;
scoresC[2] = 0;
scoresC[3] = 1;
scoresC[4] = 0;
Console.WriteLine(@" ___  ___  _   _ ___ ________ 
|__ \/ _ \| | | |_ _|__  /__ \
  / / | | | | | || |  / /  / /
 |_|| |_| | |_| || | / /_ |_| 
 (_) \__\_\\___/|___/____|(_) ");
while (i++ < 5)
{
    Console.WriteLine("Fråga " + i);
    Console.WriteLine(q[i - 1]);
    Console.WriteLine("A: " + qa[i - 1]);
    Console.WriteLine("B: " + qb[i - 1]);
    Console.WriteLine("C: " + qc[i - 1]);
    Console.Write("A/B/C: ");
    while (true)
    {
        answers[i - 1] = Console.ReadLine().ToLower();
        if (answers[i - 1] == "a")
        {
            score += scoresA[i - 1];
            Console.WriteLine("Score: " + score);
            break;
        }
        else if (answers[i - 1] == "b")
        {
            score += scoresB[i - 1];
            Console.WriteLine("Score: " + score);
            break;
        }
        else if (answers[i - 1] == "c")
        {
            score += scoresC[i - 1];
            Console.WriteLine("Score: " + score);
            break;
        }
        else
        {
            score -= 1;
            Console.Write("Try again: ");
        }
    }
}
if (score == 0)
{

    Console.WriteLine("Your score: " + score);
    Console.WriteLine("Sorry, you just lost against a rock" );
}
else if (score == 1 || score == 2)
{
    Console.WriteLine("Your score: " + score);
    Console.WriteLine("Omg, my grandma could do better.");
}
else if (score == 3 || score == 4)
{
    Console.WriteLine("Your score: " + score);
    Console.WriteLine("Good enough to pass, but not good enough so study more.");
}
else if (score == 5)
{
    Console.WriteLine("Your score: " + score);
    Console.WriteLine("Cheater alert!!! No way you’re that smart.");
}
else
{
    Console.WriteLine("Your score: " + score);
    Console.WriteLine("You didn’t just lose, you invented a new way of failing. Respect.");
}
Console.Write("Do you wish to enter editor mode? Y/N: ");
editorMode = Console.ReadLine().ToLower();
if (editorMode == "y")
{
    Console.WriteLine("Editor Mode Enabled");
}
else
{
    Environment.Exit(0);
}
i = 0;
while (i++ < 5)
{
    Console.WriteLine("Fråga " + i);
    Console.Write("Question: ");
    q[i - 1] = Console.ReadLine();
    Console.Write("A: ");
    qa[i - 1] = Console.ReadLine();
    Console.Write("B: ");
    qb[i - 1] = Console.ReadLine();
    Console.Write("C: ");
    qc[i - 1] = Console.ReadLine();
    Console.Write("Which is correct? A/B/C: ");
    while (true)
    {
        correct = Console.ReadLine().ToLower();
        if (correct == "a" || correct == "b" || correct == "c")
        {
            break;
        }
        else
        {
            Console.Write("Try again: ");
        }
    }
    if (correct == "a")
    {
        scoresA[i - 1] = 1;
        scoresB[i - 1] = 0;
        scoresC[i - 1] = 0;
    }
    else if (correct == "b")
    {
        scoresA[i - 1] = 0;
        scoresB[i - 1] = 1;
        scoresC[i - 1] = 0;
    }
    else if (correct == "c")
    {
        scoresA[i - 1] = 0;
        scoresB[i - 1] = 0;
        scoresC[i - 1] = 1;
    }
}
Console.Write("Ready for the quiz? Y/N: ");
editorMode = Console.ReadLine().ToLower();
if (editorMode == "y")
{
    Console.WriteLine("Quiz Mode Enabled");
}
else
{
    Environment.Exit(0);
}
i = 0;
score = 0;
while (i++ < 5)
{
    Console.WriteLine("Fråga " + i);
    Console.WriteLine(q[i - 1]);
    Console.WriteLine("A: " + qa[i - 1]);
    Console.WriteLine("B: " + qb[i - 1]);
    Console.WriteLine("C: " + qc[i - 1]);
    Console.Write("A/B/C: ");
    while (true)
    {
        answers[i - 1] = Console.ReadLine().ToLower();
        if (answers[i - 1] == "a")
        {
            score += scoresA[i - 1];
            Console.WriteLine("Score: " + score);
            break;
        }
        else if (answers[i - 1] == "b")
        {
            score += scoresB[i - 1];
            Console.WriteLine("Score: " + score);
            break;
        }
        else if (answers[i - 1] == "c")
        {
            score += scoresC[i - 1];
            Console.WriteLine("Score: " + score);
            break;
        }
        else
        {
            score -= 1;
            Console.Write("Try again: ");
        }
    }
}
if (score == 0)
{

    Console.WriteLine("Your score: " + score);
    Console.WriteLine("");
}
else if (score == 1 || score == 2)
{
    Console.WriteLine("Your score: " + score);
    Console.WriteLine("");
}
else if (score == 3 || score == 4)
{
    Console.WriteLine("Your score: " + score);
    Console.WriteLine("");
}
else if (score == 5)
{
    Console.WriteLine("Your score: " + score);
    Console.WriteLine("");
}
else
{
    Console.WriteLine("Your score: " + score);
    Console.WriteLine("");
}
Console.Write("Thank you for playing! Press Enter to exit.");
Console.ReadLine();