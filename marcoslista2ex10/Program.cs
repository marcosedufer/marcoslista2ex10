using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace marcoslista2ex10
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double P1, P2, media;

            Console.Write("Digite a nota da P1: ");
            P1 = Convert.ToDouble(Console.ReadLine());

            Console.Write("Digite a nota da P2: ");
            P2 = Convert.ToDouble(Console.ReadLine());

            // Cálculo da média
            media = (P1 + (P2 * 2)) / 3;

            Console.WriteLine("Média final: " + media.ToString("F2"));

            // Verificação
            if (media >= 5)
            {
                Console.WriteLine("Aluno APROVADO");
            }
            else
            {
                Console.WriteLine("Aluno REPROVADO");
            }
        }
            }
        }