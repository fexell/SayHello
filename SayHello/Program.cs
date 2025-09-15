

using System.Globalization;
using System.Text.RegularExpressions;

namespace SayHello {
    class Program {
        public static string NameCheck ( string name ) {
            while ( !Regex.IsMatch( name, @"^[a-z]+$", RegexOptions.IgnoreCase ) ) {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine( "Invalid name." );
                Console.ResetColor();
                Console.Write( "Enter a valid name: " );
                name = Console.ReadLine();
            }

            return CultureInfo.CurrentCulture.TextInfo.ToTitleCase( name.ToLower() );
        }

        public static void SayHello ( string name ) {
            name = NameCheck( name );

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine( $"Hello {name}, welcome to the program!" );
            Console.ResetColor();
        }

        static void Main ( string[] args ) {
            Console.Write( "Enter your name: " );
            SayHello( Console.ReadLine() );
        }
    }
}