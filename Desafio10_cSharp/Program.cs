using System.Data;

namespace Desafio10;
class SaqueNotas
{
    public static void Main()
    {

        Console.Write("Digite o valor para saque: R$ ");
        int valorDesejado = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("\n--- RELAÇÃO DE CÉDULAS ---");
        Saque(valorDesejado);

    }
       static void Saque( int valor)
        {
            int[] notasDisponiveis = { 200, 100, 50, 20, 10, 5, 2};
            foreach (int nota in notasDisponiveis)
            {
                int qtdNotas = valor / nota;
                valor = valor% nota;

            if (qtdNotas > 0)
            {
                Console.WriteLine($"Quantidade de notas {nota}: {qtdNotas}");
            }
                
            }
        }
        

    }
