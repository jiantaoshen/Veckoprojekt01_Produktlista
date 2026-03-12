using System.Text.RegularExpressions;

List<string> productionList = new List<string>();
string? userInput = "";
string patternLeft = @"^[A-Za-z]+$"; //(XXX)-000
string patternRight = @"^\d{3}$"; //XXX-(000)

//Funktion: Skriv ut felmeddelande i röd färg.
void ErrorMessage (string message)
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine(message);
    Console.ResetColor();
}

Console.WriteLine("Skriv in produkter. Avsluta med att skriva 'exit'. ");

while (userInput != "exit")
{
    Console.Write("Ange produkt: ");

    userInput = Console.ReadLine();

    if (userInput != null)
    {
        if (userInput.Trim().ToLower() == "exit")
        {
            productionList.Sort();
            Console.WriteLine("\nDu angav följande produkter (sorterade):");
            foreach (string production in productionList)
            {
                Console.WriteLine("*  " + production);
            }
            break;
        }
        else if (userInput.IndexOf('-') != -1)
        {
            string[] splitUserInput = userInput.Trim().Split('-');
            
            if (Regex.IsMatch(splitUserInput[0], patternLeft))
            {
                if (Regex.IsMatch(splitUserInput[1], patternRight))
                {
                    ushort number = Convert.ToUInt16(splitUserInput[1]);

                    if (number >= 200 && number <= 500)
                    {
                        productionList.Add(userInput);
                    }
                    else ErrorMessage("Den numeriska delen måste vara mellan 200 och 500");
                }
                else ErrorMessage("Felaktigt format på högra delen av produktnumret");
            }
            else ErrorMessage("Felaktigt format på vänstra delen av produktnumret");
        }
        else ErrorMessage("Formatet saknar '-'");
    }
    else ErrorMessage("Du får inte ange ett tomt värde");
}