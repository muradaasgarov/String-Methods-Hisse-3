Console.Write("Bir simvol daxil edin: ");
char simvol = Convert.ToChar(Console.ReadLine());

if (char.IsDigit(simvol))
{
    Console.WriteLine("Digit");
}
else
{
    Console.WriteLine("Not Digit");
}
