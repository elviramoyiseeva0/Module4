namespace Module4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            Console.Write("enter text: ");
            string text = Console.ReadLine();

            text = text.ToLower();

            for (int i = 0; i < text.Length; i++)
            {
                char letter = text[i];

                switch (letter)
                {
                    case 'a': Console.Write(".- "); break;
                    case 'b': Console.Write("-... "); break;
                    case 'c': Console.Write("-.-. "); break;
                    case 'd': Console.Write("-.. "); break;
                    case 'e': Console.Write(". "); break;
                    case 'f': Console.Write("..-. "); break;
                    case 'g': Console.Write("--. "); break;
                    case 'h': Console.Write(".... "); break;
                    case 'i': Console.Write(".. "); break;
                    case 'j': Console.Write(".--- "); break;
                    case 'k': Console.Write("-.- "); break;
                    case 'l': Console.Write(".-.. "); break;
                    case 'm': Console.Write("-- "); break;
                    case 'n': Console.Write("-. "); break;
                    case 'o': Console.Write("--- "); break;
                    case 'p': Console.Write(".--. "); break;
                    case 'q': Console.Write("--.- "); break;
                    case 'r': Console.Write(".-. "); break;
                    case 's': Console.Write("... "); break;
                    case 't': Console.Write("- "); break;
                    case 'u': Console.Write("..- "); break;
                    case 'v': Console.Write("...- "); break;
                    case 'w': Console.Write(".-- "); break;
                    case 'x': Console.Write("-..- "); break;
                    case 'y': Console.Write("-.-- "); break;
                    case 'z': Console.Write("--.. "); break;
                    case ' ': Console.Write("/ "); break;
                }
            }
            Console.WriteLine();

            Console.Write("enter morse code: ");
            string morse = Console.ReadLine();

            string[] symbols = morse.Split(' ');

            for (int i = 0; i < symbols.Length; i++)
            {
                string morseSymbol = symbols[i];

                switch (morseSymbol)
                {
                    case ".-": Console.Write("a"); break;
                    case "-...": Console.Write("b"); break;
                    case "-.-.": Console.Write("c"); break;
                    case "-..": Console.Write("d"); break;
                    case ".": Console.Write("e"); break;
                    case "..-.": Console.Write("f"); break;
                    case "--.": Console.Write("g"); break;
                    case "....": Console.Write("h"); break;
                    case "..": Console.Write("i"); break;
                    case ".---": Console.Write("j"); break;
                    case "-.-": Console.Write("k"); break;
                    case ".-..": Console.Write("l"); break;
                    case "--": Console.Write("m"); break;
                    case "-.": Console.Write("n"); break;
                    case "---": Console.Write("o"); break;
                    case ".--.": Console.Write("p"); break;
                    case "--.-": Console.Write("q"); break;
                    case ".-.": Console.Write("r"); break;
                    case "...": Console.Write("s"); break;
                    case "-": Console.Write("t"); break;
                    case "..-": Console.Write("u"); break;
                    case "...-": Console.Write("v"); break;
                    case ".--": Console.Write("w"); break;
                    case "-..-": Console.Write("x"); break;
                    case "-.--": Console.Write("y"); break;
                    case "--..": Console.Write("z"); break;
                }
            }
            Console.WriteLine();
        }
    }
}
