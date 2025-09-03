using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Semana3_Fundamentos
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //solicitar e imprimir el nombre ,  la edad y estatura de un alumno
            //ademas mostrar en que año nacio

            //ENTRADA (declarar variables)

            string nombre;        //nombre: Juan Perez
            int edad;             //edad: 20
            float estatura;      //estatura: 1.78
            int anioDEnacimiento; //año

            //PROCESO (logica)
            Console.WriteLine("Ingrese su nombre: ");
            nombre = Console.ReadLine();    //Leer ingresando x teclado
            Console.Beep(1000, 100);
            Console.WriteLine("Ingrese su edad: ");
            edad = int.Parse(Console.ReadLine());
            Console.Beep(40, 400);
            Console.WriteLine("Ingrese su estatura");
            estatura = float.Parse(Console.ReadLine());
            Console.Beep(1300, 1000);
            anioDEnacimiento = 2025 - edad;

            //SALIDA (mostrar los resultados)
            Console.WriteLine("Bienvenido!!!");
            Console.WriteLine(nombre + "Tu edad es: " + edad);
            Console.WriteLine("Tu naciste el año " + anioDEnacimiento);

            Console.ReadKey();
        }
    }
}
