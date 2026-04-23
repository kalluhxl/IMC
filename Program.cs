using System;

namespace IMC
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            Console.WriteLine("Digite seu peso em kg:");
            if (double.TryParse(Console.ReadLine(), out double peso) && peso > 0)
            {
                
                Console.WriteLine("Digite sua altura em metros:");
                if (double.TryParse(Console.ReadLine(), out double altura) && altura > 0)
                {
                    
                    double imc = CalcularIMC(peso, altura);

                    
                    Console.WriteLine($"Seu IMC é: {imc:F2}");

                    
                    Console.WriteLine(ClassificarIMC(imc));
                }
                else
                {
                    Console.WriteLine("Por favor, insira uma altura válida.");
                }
            }
            else
            {
                Console.WriteLine("Por favor, insira um peso válido.");
            }
        }

        static double CalcularIMC(double peso, double altura)
        {
            return peso / (altura * altura);
        }

        static string ClassificarIMC(double imc)
        {
            if (imc < 18.5)
            {
                return "Abaixo do peso";
            }
            else if (imc >= 18.5 && imc < 24.9)
            {
                return "Peso normal";
            }
            else if (imc >= 25 && imc < 29.9)
            {
                return "Sobrepeso";
            }
            else
            {
                return "Obesidade";
            }
        }
    }
}
