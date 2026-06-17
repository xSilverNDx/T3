using System;

namespace GestorCarteraMinera
{
    public class ProyectoMinero
    {
        public string Nombre { get; set; }
        public decimal? MontoAnterior { get; set; }
        public decimal MontoActual { get; set; }

        public ProyectoMinero(string nombre, decimal montoActual, decimal? montoAnterior = null)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                throw new ArgumentException("El nombre del proyecto es obligatorio.", nameof(nombre));

            Nombre = nombre;
            MontoActual = montoActual;
            MontoAnterior = montoAnterior;
        }

        // Calcula la variación porcentual respecto al monto anterior.
        // Si el proyecto es nuevo (sin monto anterior), retorna 0.
        public decimal CalcularVariacionPorcentual()
        {
            if (MontoAnterior == null || MontoAnterior == 0)
                return 0;

            return Math.Round(((MontoActual - MontoAnterior.Value) / MontoAnterior.Value) * 100, 2);
        }

        // Clasifica el proyecto según su estado: Nuevo, Modificado o Sin cambios.
        public string ObtenerEstado()
        {
            if (MontoAnterior == null)
                return "Nuevo";

            if (MontoActual == MontoAnterior.Value)
                return "Sin cambios";

            return "Modificado";
        }
    }
}