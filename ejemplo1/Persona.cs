using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ejemplo1
{
    internal class Persona
    {
        // PERSONA: Edad,Sueldo , Nombre
        // ATRIBUTOS O MIEMBROS

        private int edad;
        private float sueldo;
        private string nombre;

        public Persona(string nombre)
        {

            this.nombre = nombre;
        }

        public void setEdad(int e)
        {

            edad = e;
        }

        public int getEdad()
        {
            return edad;

        }


        public string saludar()
        {
            return "Hola Soy ..." + nombre;

        }
        public string saludar(string persona)
        {
            return "Hola"+persona+" Soy ..." + this.nombre;

        }


    }
}
