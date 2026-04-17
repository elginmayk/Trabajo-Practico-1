using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ejemplo1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Persona p1 = new Persona("LESLY");

            //p1.setEdad(20);
            //Console.WriteLine(p1.saludar());
            //Console.WriteLine(p1.saludar("Carolina"));

            //Console.WriteLine("La edad de la Persona: " + p1.getEdad());


            Console.WriteLine("----------------------------------");
            Botella b1 = new Botella("Rojo", "Plastico");
            Console.WriteLine("Capacidad Botella: " + b1.Capacidad);
            Console.WriteLine("La cantidad actual es: " + b1.Cantidadactual);
            
            b1.recargar(20);
            Console.WriteLine("La cantidad actual es:" + b1.Cantidadactual);
            
            
            b1.recargar();
            Console.WriteLine("La cantidad actual es:" + b1.Cantidadactual);

            //b1.Capacidad = 150;

            //Console.WriteLine("Capacidad de botella:"+b1.Capacidad);

            //Console.WriteLine("----------------------------------"); 

            //Perro pe1=new Perro();

            //pe1.Nombre = "Firulais";
            //pe1.Color = "Marron";
            //pe1.Origen = "Español";

            //Console.WriteLine("----------------------------------");
            //Console.WriteLine("MASCOTA:" + pe1.Nombre +"/n "+ pe1.Origen+" " + pe1.Color);


            Console.ReadKey();

        }
    }
}
