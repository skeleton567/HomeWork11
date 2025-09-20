
using System.Numerics;
using System.Text.Json;
using System.Xml.Linq;
using HomeWork11;


#region Task 1

File.WriteAllLines("log.txt", new[] { "Hello",
"My",
"Name",
"Is",
"Tom" });


var line = Console.ReadLine();

int.TryParse(line, out int intLine);

var lines = File.ReadAllLines("log.txt");


var lineAtIndex = lines.Length > intLine - 1 ? lines[intLine - 1] : null;

Console.WriteLine(lineAtIndex);

#endregion



#region Task 2

var n = Console.ReadLine();
int.TryParse(n, out int number);

using (StreamWriter writer = new StreamWriter("table.txt"))
{
    for (int i = 1; i <= 9; i++)
    {
        var lineToWrite = string.Empty;
        for (int j = 1; j <= number; j++)
        {
            lineToWrite += $"{j} * {i} = {j * i}\t";
        }
        writer.WriteLine(lineToWrite);
    }
}

File.ReadAllLines("table.txt").ToList().ForEach(Console.WriteLine);

#endregion

#region Task 3

var jsonPath = "C:\\Users\\A\\source\\repos\\HomeWork11\\HomeWork11\\birthday.json";

var jsonString = File.ReadAllText(jsonPath);

var days = JsonSerializer.Deserialize<BirthDay>(jsonString);


var currentDate = DateTime.Parse(days.currentDate);
var birthday = DateTime.Parse(days.birthday);

var diff = (birthday - currentDate).Days;

Console.WriteLine($"Days until birthday: {diff}");

#endregion

#region Task 4 

var jsonPath1 = "C:\\Users\\A\\source\\repos\\HomeWork11\\HomeWork11\\cipher.json";

var jsonString1 = File.ReadAllText(jsonPath1);

var word = JsonSerializer.Deserialize<Word>(jsonString1);

var decryptedWord = string.Empty;

foreach (var letter in word.word)
{
    if(char.IsUpper(letter) && (letter + word.key) > 'Z')
    {
        decryptedWord += (char)(letter + word.key - 26);
        continue;
    }

    decryptedWord += (char)(letter + word.key);
}

Console.WriteLine($"Decrypted word: {decryptedWord}");

#endregion