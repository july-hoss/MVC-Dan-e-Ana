using System;
using System.Collections.Generic;
using System.Text;

namespace MVC__ana_e_dan_
{
    internal class Interface
    {
        public void menu()
        {
            int op;

            Console.WriteLine("-----------------------");
            Console.WriteLine("| 1-Criar um produto  |");
            Console.WriteLine("| 2-Listar o produto  |");
            Console.WriteLine("| 3-Atualizar o prduto|");
            Console.WriteLine("| 4-Deletar o produto |");
            Console.WriteLine("| 4-Sair do programa  |");
            Console.WriteLine("-----------------------");

            op = Convert.ToInt32(Console.ReadLine());


            switch (op)
            {
                case 1:
                    Console.WriteLine("Criando");
                    break;

                case 2:
                    Console.WriteLine("Listando");
                    break;
                case 3:
                    Console.WriteLine("Atualiznado");
                    break;
                case 4:
                    Console.WriteLine("Deletando");
                    break;
                case 5:
                    Console.WriteLine("Saindo");
                    break;
            }

        }


    }
}
