using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticaJugador
{
    public class Jugador
    {
        private string nombre;
        private int vida;
        private double oro;
        private bool npc;
        private int resistencia;

        public string Nombre
        {
            get { return nombre; }
        }
        public int Vida
        {
            get { return vida; }
        }
        public double Oro
        {
            get { return oro; }
        }
        public bool Npc
        {
            get { return npc; }
        }
        public int Resistencia
        {
            get { return resistencia; }
        }
        public Jugador()
        {
        }
        public Jugador(string nombre)
        {
            if (nombre == null)
            {
                throw new NullReferenceException();
            }

            this.nombre = nombre;
            this.vida = 100;
            this.oro = 0;
            this.npc = false;
            this.resistencia = 50;
        }
        public void CambiarNombre(string nuevoNombre)
        {
            if (nuevoNombre == null)
            {
                throw new NullReferenceException();
            }

            nombre = nuevoNombre;
        }

        public void AnyadirOro(int cantidad)
        {
            oro += cantidad;
        }
        public void QuitarOro(int cantidad)
        {
            if (cantidad > oro)
            {
                throw new ArgumentOutOfRangeException();
            }

            oro -= cantidad;
        }
        public void AsignarNPC()
        {
            npc = true;
        }

        public void DesasignarNPC()
        {
            npc = false;
        }
        public void AnyadirResistencia()
        {
            if (npc)
            {
                throw new Exception("Error de resistencia, este personaje es un npc");
            }

            resistencia += 10;
        }
        public void QuitarResistencia()
        {
            if (resistencia <= 0)
            {
                throw new ArgumentOutOfRangeException();
            }

            resistencia -= 10;
        }
        public void QuitarVida(int cantidad)
        {
            vida -= cantidad;
        }
    }
}
    
