Console.Write("Birinci simvolu daxil edin: ");
char birinci = Convert.ToChar(Console.ReadLine());

Console.Write("Ikinci simvolu daxil edin: ");
char ikinci = Convert.ToChar(Console.ReadLine());

if (birinci == ikinci)
{
    Console.WriteLine("Simvollar eynidir");
}
else
{
    Console.WriteLine("Simvollar ferqlidir");
}
