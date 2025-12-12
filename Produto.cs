using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace _12_de_dez_atividades
{
    public class Produto
    {
        public int Id;

        public string Nome;
        public double Preco;

        public int Estoque;

        public string ExibirInformacoes()
        {
            return $"Id: {Id}| Nome: {Nome} | Preço: R$ {Preco} | Estoque: {Estoque}";
        }


        public void AdicionarEstoque(int quantidade)
        {
            if (quantidade > 0)
            {
                Estoque += quantidade;
                Console.WriteLine("estoque adicionado!");
            }
            else
            {
                Console.WriteLine("quantidade invalida!");
            }
        }

        public void RemoverEstoque(int quantidade)
        {
            if (quantidade > Estoque)
            {
                Estoque -= quantidade;
                Console.WriteLine("estoque removido!");
            }
               else
            {
                Console.WriteLine("quantidade invalida!");
            }
        }


    }
}