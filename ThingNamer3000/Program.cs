Console.WriteLine("What kind of thing are we talking about?");
string a = Console.ReadLine(); //gets the variable asked above
Console.WriteLine("How would you describe it? Big? Azure? Tattered?");
string b = Console.ReadLine(); //gets the variable that will describe the thing
string c = "of Doom"; // adds the doom to c
string d = "3000"; // adds 3000 to d
Console.WriteLine("The " + b + " " + a + c + " " + d + "!");