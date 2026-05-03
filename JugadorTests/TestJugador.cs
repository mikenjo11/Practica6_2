using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using PracticaJugador;

namespace JugadorTests
{
    [TestClass]
    public class TestJugador
    {

        [TestMethod]
        public void CrearJugador_NombreAsh_NombreCorrecto()
        {
            Jugador jugador = new Jugador("Ash");

            Assert.AreEqual("Ash", jugador.Nombre);
        }

        [TestMethod]
        public void AnyadirOro_Cantidad50_OroAumenta()
        {
            Jugador jugador = new Jugador("Ash");

            jugador.AnyadirOro(50);

            Assert.AreEqual(50, jugador.Oro);
        }

        [TestMethod]
        public void QuitarVida_Cantidad20_VidaDisminuye()
        {
            Jugador jugador = new Jugador("Ash");

            jugador.QuitarVida(20);

            Assert.AreEqual(80, jugador.Vida);
        }

        [TestMethod]
        public void CrearJugador_NpcInicial_EsFalse()
        {
            Jugador jugador = new Jugador("Ash");

            Assert.IsFalse(jugador.Npc);
        }
        [TestMethod]
        public void AsignarNPC_PasaATrue()
        {
            Jugador jugador = new Jugador("Ash");

            jugador.AsignarNPC();

            Assert.IsTrue(jugador.Npc);
        }
        [TestMethod]
        public void AsignarYDesasignarNPC_VuelveAFalse()
        {
            Jugador jugador = new Jugador("Ash");

            jugador.AsignarNPC();
            jugador.DesasignarNPC();

            Assert.IsFalse(jugador.Npc);
        }
        [TestMethod]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void QuitarOro_MayorQueDisponible_LanzaExcepcion()
        {
            Jugador jugador = new Jugador("Ash");

            jugador.QuitarOro(100);
        }
        [TestMethod]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void QuitarResistencia_SinResistencia_LanzaExcepcion()
        {
            Jugador jugador = new Jugador("Ash");

            jugador.QuitarResistencia();
            jugador.QuitarResistencia(); 
            jugador.QuitarResistencia(); 
            jugador.QuitarResistencia(); 
            jugador.QuitarResistencia(); 
            jugador.QuitarResistencia(); 
        }
        [TestMethod]
        [ExpectedException(typeof(NullReferenceException))]
        public void CambiarNombre_Null_LanzaExcepcion()
        {
            Jugador jugador = new Jugador("Ash");

            jugador.CambiarNombre(null);
        }
        [TestMethod]
        [ExpectedException(typeof(NullReferenceException))]
        public void Constructor_Null_LanzaExcepcion()
        {
            Jugador jugador = new Jugador(null);
        }
        [TestMethod]
        [ExpectedException(typeof(Exception))]
        public void AnyadirResistencia_SiendoNPC_LanzaExcepcion()
        {
            Jugador jugador = new Jugador("Ash");
            jugador.AsignarNPC();

            jugador.AnyadirResistencia();
        }
    }
}
