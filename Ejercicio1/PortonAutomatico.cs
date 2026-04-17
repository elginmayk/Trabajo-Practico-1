using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio1
{
    internal class PortonAutomatico
    {

        //PROPIEDADES PRICIPAL

        public int Apertura { get; set; }

        //propiedades derivadas

        public bool EstaCerrado
        {
            get { return Apertura == 0; }
        }
        public bool estaAbiertoCompleto { 
        
            get { return Apertura == 100; } 
        
        }
        //constructor vacio
        public PortonAutomatico()
        {
            Apertura = 0;
        }

        // Constructor con parámetro
        public PortonAutomatico(int aperturaInicial)
        {
            if (aperturaInicial < 0)
                Apertura = 0;
            else if (aperturaInicial > 100)
                Apertura = 100;
            else
                Apertura = aperturaInicial;
        }


        //A) Metodos Obligatorios 


        public void Abrir()
        {
            if (Apertura == 100)
            {
                Console.WriteLine("Ya está abierto al 100%");
            }
            else
            {
                Apertura = 100;
            }
        }

        public void Cerrar()
        {
            if (Apertura == 0)
            {
                Console.WriteLine("Ya está completamente cerrado");
            }
            else
            {
                Apertura = 0;
            }
        }


        public void MostrarEstado()
        {
            if (Apertura == 0)
            {
                Console.WriteLine("Cerrado");
            }
            else if (Apertura == 100)
            {
                Console.WriteLine("Abierto total (100%)");
            }
            else
            {
                Console.WriteLine("Abierto parcial (" + Apertura + "%)");
            }
        }
        //Parte B – peatonal (sobrecarga):

        public void Abrir(int porcentaje)
        {
            if (porcentaje < 1 || porcentaje > 99)
            {
                Console.WriteLine("Porcentaje inválido. Debe ser 1–99.");
                return;
            }

            Apertura = porcentaje;
        }

        public void AbrirPeatonal()
        {
            Apertura = 20;
        }


        // ===== PARTE C – MEJORAS =====
        public void Stop()
        {
            Console.WriteLine("Movimiento detenido");
        }

        public bool Toggle()
        {
            if (EstaCerrado)
            {
                Apertura = 100;
                return true;
            }
            else
            {
                Apertura = 0;
                return false;
            }
        }








    }
}
