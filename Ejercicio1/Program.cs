using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio1
{
    internal class Program
    {
        static void Main(string[] args)
        {

            // 1. Iniciar cerrado, Abrir()
            PortonAutomatico porton = new PortonAutomatico();
            porton.Cerrar();
            porton.MostrarEstado();
            Console.WriteLine();

            //// 2. AbrirPeatonal desde 100
            //porton.AbrirPeatonal();
            //porton.MostrarEstado();
            //Console.WriteLine();

            //// 3. Cerrar
            //porton.Cerrar();
            //porton.MostrarEstado();
            //Console.WriteLine();

            //// 4. Abrir con porcentaje inválido
            //porton.Abrir(105);
            //Console.WriteLine();

            //// 5. Simulación
            //porton.Abrir(10);
            //porton.MostrarEstado();
            //porton.Stop();


        }
    }
}
