using System;

namespace Aula4 {
    class Format {
        static void Main(string[] args){
            string produto = "Peixe";
            double real = 5.63;
            double peso = 8.00;

            Console.WriteLine("Produto......: {0,13}\n", produto);
            Console.WriteLine("Quilo........: {0,15:c}\n", real);
            Console.WriteLine("Peso.........: {0,15:c}\n", peso);
            Console.WriteLine("Preço........: {0,16:c}\n", peso*real);
        }
    }
}