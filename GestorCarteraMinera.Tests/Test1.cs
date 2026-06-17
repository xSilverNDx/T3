using Microsoft.VisualStudio.TestTools.UnitTesting;
using GestorCarteraMinera;

namespace GestorCarteraMinera.Tests
{
    [TestClass]
    public class ProyectoMineroTests
    {
        [TestMethod]
        public void CalcularVariacionPorcentual_ProyectoModificado_RetornaVariacionCorrecta()
        {
            // Arrange: Proyecto Coroccohuayco según la lectura (US$ 590 -> US$ 1,500 millones)
            var proyecto = new ProyectoMinero("Integración Coroccohuayco", 1500, 590);

            // Act
            decimal variacion = proyecto.CalcularVariacionPorcentual();

            // Assert: (1500-590)/590*100 = 154.24%
            Assert.AreEqual(154.24m, variacion);
        }

        [TestMethod]
        public void CalcularVariacionPorcentual_ProyectoNuevo_RetornaCero()
        {
            // Arrange
            var proyecto = new ProyectoMinero("Reposición Ferrobamba", 1753);

            // Act
            decimal variacion = proyecto.CalcularVariacionPorcentual();

            // Assert
            Assert.AreEqual(0, variacion);
        }

        [TestMethod]
        public void ObtenerEstado_SinMontoAnterior_RetornaNuevo()
        {
            var proyecto = new ProyectoMinero("Mina Justa Subterránea", 500);
            Assert.AreEqual("Nuevo", proyecto.ObtenerEstado());
        }

        [TestMethod]
        public void ObtenerEstado_MontoCambiado_RetornaModificado()
        {
            // Arrange: Proyecto Yumpag según la lectura (US$ 81 -> US$ 110 millones)
            var proyecto = new ProyectoMinero("Yumpag", 110, 81);
            Assert.AreEqual("Modificado", proyecto.ObtenerEstado());
        }

        [TestMethod]
        public void ObtenerEstado_MontoIgual_RetornaSinCambios()
        {
            var proyecto = new ProyectoMinero("Proyecto Estable", 200, 200);
            Assert.AreEqual("Sin cambios", proyecto.ObtenerEstado());
        }
    }

    [TestClass]
    public class CarteraProyectosTests
    {
        [TestMethod]
        public void CalcularInversionTotal_VariosProyectos_RetornaSumaCorrecta()
        {
            // Arrange
            var cartera = new CarteraProyectos();
            cartera.AgregarProyecto(new ProyectoMinero("Proyecto A", 1000));
            cartera.AgregarProyecto(new ProyectoMinero("Proyecto B", 2000));

            // Act
            decimal total = cartera.CalcularInversionTotal();

            // Assert
            Assert.AreEqual(3000, total);
        }

        [TestMethod]
        public void ObtenerProyectosPorEstado_FiltraNuevos_RetornaListaCorrecta()
        {
            // Arrange
            var cartera = new CarteraProyectos();
            cartera.AgregarProyecto(new ProyectoMinero("Proyecto Nuevo", 500));
            cartera.AgregarProyecto(new ProyectoMinero("Proyecto Viejo", 600, 600));

            // Act
            var nuevos = cartera.ObtenerProyectosPorEstado("Nuevo");

            // Assert
            Assert.AreEqual(1, nuevos.Count);
            Assert.AreEqual("Proyecto Nuevo", nuevos[0].Nombre);
        }
    }
}