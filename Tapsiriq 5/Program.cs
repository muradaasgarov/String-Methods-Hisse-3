Console.Write("Bir simvol daxil edin: ");
char simvol = Convert.ToChar(Console.ReadLine());

if (char.IsLetter(simvol))
{
    Console.WriteLine("Bu herfdir");
}
else if (char.IsDigit(simvol))
{
    Console.WriteLine("Bu reqemdir");
}
else
{
    Console.WriteLine("Bu basqa simvoldur");
}
