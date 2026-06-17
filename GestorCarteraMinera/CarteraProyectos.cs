using System;
using System.Collections.Generic;
using System.Linq;

namespace GestorCarteraMinera
{
    public class CarteraProyectos
    {
        private readonly List<ProyectoMinero> _proyectos = new List<ProyectoMinero>();

        public void AgregarProyecto(ProyectoMinero proyecto)
        {
            if (proyecto == null)
                throw new ArgumentNullException(nameof(proyecto));

            _proyectos.Add(proyecto);
        }

        public decimal CalcularInversionTotal()
        {
            return _proyectos.Sum(p => p.MontoActual);
        }

        public List<ProyectoMinero> ObtenerProyectosPorEstado(string estado)
        {
            return _proyectos.Where(p => p.ObtenerEstado() == estado).ToList();
        }

        public int ContarProyectos()
        {
            return _proyectos.Count;
        }
    }
}