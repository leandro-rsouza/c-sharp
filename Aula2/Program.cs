using System;

namespace Aula2 {
    class Program {
        static void Main(string[] args) {
            Console.WriteLine("Hello, World!");
            if(args.GetLength(0) > 0) {
                Console.Write(args.GetValue(0)); // Execução do Código: program b -> Imprimir o parâmetro "b" que foi repassado, caso contrário, ocorrerá erro!
            }
        }
    }
}