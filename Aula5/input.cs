using System;

namespace Aula5 {
    class Input {
        static void Main (string[] args){
            int v1, v2, res;

            Console.Write("Digite o valor: ");
            v1 = int.Parse(Console.ReadLine());

            Console.Write("Digite outro valor: ");
            v2 = int.Parse(Console.ReadLine());

            res = v1 + v2;
            Console.Write("Soma de {0} e {1} é {2}: ", v1, v2, res);
        }
    }
}