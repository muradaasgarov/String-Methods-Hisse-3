Console.Write("Bir ingilis herfi daxil edin: ");
char herf = Convert.ToChar(Console.ReadLine());

herf = char.ToLower(herf);

if (herf == 'a' || herf == 'e' || herf == 'i' || herf == 'o' || herf == 'u')
{
    Console.WriteLine("Bu saitdir");
}
else
{
    Console.WriteLine("Bu samitdir");
}
