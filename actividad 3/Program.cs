using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace actividad_3
{
    public class Unidad_Emergencia
    {
        string Codigo { get; set; }
        string Ubicacion { get; set; }
        public Unidad_Emergencia(string codigo, string ubicacion)
        {
            Codigo = codigo;
            Ubicacion = ubicacion;
        }
        public virtual void Responder_Incidente()
        {
            Console.WriteLine("La ayuda está en camino ");
        }
        
        
    
        public class Ambulancia : Unidad_Emergencia
        {
        public Ambulancia() : base("", "")
        {
           
        }
        public override void Responder_Incidente()
        {
            Console.WriteLine("La ambulancia recibido un" + Codigo + " va en camino al incidente en " +Ubicacion);
        }
        }
        public class Bomberos : Unidad_Emergencia
        {
        public Bomberos() : base("", "")
        {

        }
        public override void Responder_Incidente()
        {
            Console.WriteLine("Los bomberos han recibido un" + Codigo + " va en camino al incidente en " + Ubicacion);
        }
        }
        public class Patrulla : Unidad_Emergencia
        {
            public Patrulla() : base("", "")
            {

            }
            public override void Responder_Incidente()
            {
                Console.WriteLine("La patrulla a recibido un " + Codigo + "va en camino al incidente en" + Ubicacion);
            }
        }
   
        static void Main(string[] args)
        {
            Ambulancia ambulancia = new Ambulancia();
            ambulancia.Codigo = " codigo Rojo ";
            ambulancia.Ubicacion = " Calle 20 de noviembre ";
            ambulancia.Responder_Incidente();
            Bomberos bomberos = new Bomberos();
            bomberos.Codigo = " codigo Fuego ";
            bomberos.Ubicacion = " El amazonas ";
            bomberos.Responder_Incidente();
            Patrulla patrulla = new Patrulla();
            patrulla.Codigo = " codigo Azul =Robo ";
            patrulla.Ubicacion = " Villa del prado 2 ";
            patrulla.Responder_Incidente();
        }
    }
}
