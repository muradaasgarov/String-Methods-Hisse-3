Console.Write("Ingilis elifbasindan kicik herf daxil edin: ");
char herf = Convert.ToChar(Console.ReadLine());

int yer = herf - 'a' + 1;

Console.WriteLine("Bu herf elifbada " + yer + "-ci yerdedir");
