using System;
using System.Linq;

namespace Module2_LanguageFundamentals
{
    class Program
    {
        static void Main(string[] args)
        {
            // =====================================================
            // 9. Declarare variabile
            // =====================================================
            int varsta = 25;
            double salariu = 4500.75;
            string nume = "Andrei";
            bool esteStudent = false;
            DateTime dataNasterii = new DateTime(1999, 10, 15);

            Console.WriteLine("=== Variabile ===");
            Console.WriteLine($"{nume}, Varsta: {varsta}, Salariu: {salariu}");
            Console.WriteLine();

            // =====================================================
            // 10. var vs tipizare explicită
            // =====================================================
            int x = 10;
            var y = 20;

            Console.WriteLine("=== var vs explicit ===");
            Console.WriteLine($"x = {x}, y = {y}");
            Console.WriteLine();

            // =====================================================
            // 11. Constante
            // =====================================================
            const double PI = 3.14159;
            const double TVA = 0.19;

            Console.WriteLine("=== Constante ===");
            Console.WriteLine($"PI = {PI}, TVA = {TVA}");
            Console.WriteLine();

            // =====================================================
            // 12. Media a 3 numere
            // =====================================================
            int n1 = 10, n2 = 20, n3 = 30;
            double media = (n1 + n2 + n3) / 3.0;

            Console.WriteLine("=== Media a 3 numere ===");
            Console.WriteLine($"Media: {media}");
            Console.WriteLine();

            // =====================================================
            // 13. Validare utilizator
            // =====================================================
            string email = "test@email.com";
            bool esteAdult = varsta >= 18;
            bool emailValid = email.Contains("@") && email.Contains(".");

            Console.WriteLine("=== Validare utilizator ===");
            if (esteAdult && emailValid)
                Console.WriteLine("Date valide");
            else
                Console.WriteLine("Date invalide");
            Console.WriteLine();

            // =====================================================
            // 14. Tipul unui număr
            // =====================================================
            int numar = -5;

            Console.WriteLine("=== Tip număr ===");
            if (numar > 0)
                Console.WriteLine("Pozitiv");
            else if (numar < 0)
                Console.WriteLine("Negativ");
            else
                Console.WriteLine("Zero");
            Console.WriteLine();

            // =====================================================
            // 15. Numere pare 1 - 100
            // =====================================================
            Console.WriteLine("=== Numere pare (for) ===");
            for (int i = 2; i <= 100; i += 2)
                Console.Write(i + " ");
            Console.WriteLine("\n");

            Console.WriteLine("=== Numere pare (while) ===");
            int j = 2;
            while (j <= 100)
            {
                Console.Write(j + " ");
                j += 2;
            }
            Console.WriteLine("\n");

            Console.WriteLine("=== Numere pare (foreach) ===");
            foreach (int n in Enumerable.Range(1, 100))
            {
                if (n % 2 == 0)
                    Console.Write(n + " ");
            }
            Console.WriteLine("\n");

            // =====================================================
            // 16. Factorial
            // =====================================================
            Console.WriteLine("=== Factorial ===");
            Console.WriteLine($"Factorial 5 = {Factorial(5)}");
            Console.WriteLine();

            // =====================================================
            // 18. Try-Catch-Finally (împărțire la zero)
            // =====================================================
            Console.WriteLine("=== Try-Catch ===");
            try
            {
                int a = 10;
                int b = 0;
                int rezultat = a / b;
            }
            catch (DivideByZeroException)
            {
                Console.WriteLine("Eroare: împărțire la zero!");
            }
            finally
            {
                Console.WriteLine("Bloc finally executat");
            }
            Console.WriteLine();

            // =====================================================
            // 19. Excepție personalizată
            // =====================================================
            Console.WriteLine("=== Excepție personalizată ===");
            try
            {
                VerificaVarsta(15);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            Console.WriteLine("\nProgram terminat.");
            Console.ReadLine();
        }

        // =====================================================
        // Metodă factorial
        // =====================================================
        static int Factorial(int n)
        {
            int rezultat = 1;
            for (int i = 1; i <= n; i++)
                rezultat *= i;

            return rezultat;
        }

        // =====================================================
        // Metodă cu excepție personalizată
        // =====================================================
        static void VerificaVarsta(int varsta)
        {
            if (varsta < 18)
                throw new VarstaInvalidaException("Utilizatorul este minor!");
        }
    }

    // =====================================================
    // Excepție personalizată
    // =====================================================
    class VarstaInvalidaException : Exception
    {
        public VarstaInvalidaException(string mesaj) : base(mesaj) { }
    }
}
