using System.Text.RegularExpressions;

string regPattern = @"\w*рек\w*";

Regex regex = new Regex(regPattern, RegexOptions.IgnoreCase | RegexOptions.Compiled);

string text = "Ехал грека через Реку, видит грека в реке рак. Сунул грека руку в реку, рак за руку грека цап";

var matches = regex.Matches(text);
if(matches.Count > 0)
{
    foreach(Match match in matches)
        Console.WriteLine(match.Value);
}

string[] emails =
{
    "jonny@mail.com",
    "mikky@",
    "donny@gmail"
};

regPattern = @"\w+@\w+\.[a-zA-Z]{2,}";
//regex = new Regex(regPattern);
foreach(var e in emails)
    Console.WriteLine($"{e}: {Regex.IsMatch(e, regPattern)}");

string spaceText = "    Системное         администрирование — позволяют      быстро находить  и      заменять  конфигурационные     параметры в файлах, а также               анализировать вывод системных команд   ";

regPattern = @"\s{2,}";
regex = new Regex(regPattern);

string textResult = regex.Replace(spaceText, " ").Trim();
Console.WriteLine(textResult);