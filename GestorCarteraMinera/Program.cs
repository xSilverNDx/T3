using System;

namespace GestorCarteraMinera
{
    class Program
    {
        static void Main(string[] args)
        {
            var cartera = new CarteraProyectos();

            // Proyectos nuevos incorporados en la actualización 2024
            cartera.AgregarProyecto(new ProyectoMinero("Reposición Ferrobamba", 1753));
            cartera.AgregarProyecto(new ProyectoMinero("Coimolache Sulfuros", 598));
            cartera.AgregarProyecto(new ProyectoMinero("Mina Justa Subterránea", 500));
            cartera.AgregarProyecto(new ProyectoMinero("Reposición Colquijirca", 431));
            cartera.AgregarProyecto(new ProyectoMinero("Ampliación Huancapeti", 345));
            cartera.AgregarProyecto(new ProyectoMinero("Ampliación Huachocolpa", 167));

            // Proyectos que modificaron su monto de inversión
            cartera.AgregarProyecto(new ProyectoMinero("Integración Coroccohuayco", 1500, 590));
            cartera.AgregarProyecto(new ProyectoMinero("Yumpag", 110, 81));

            Console.WriteLine("=== Cartera de Proyectos de Inversión Minera ===");
            Console.WriteLine();

            foreach (var estado in new[] { "Nuevo", "Modificado", "Sin cambios" })
            {
                var proyectos = cartera.ObtenerProyectosPorEstado(estado);
                Console.WriteLine($"Proyectos {estado} ({proyectos.Count}):");
                foreach (var p in proyectos)
                {
                    Console.WriteLine($"  - {p.Nombre}: US$ {p.MontoActual} millones (variación: {p.CalcularVariacionPorcentual()}%)");
                }
                Console.WriteLine();
            }

            Console.WriteLine($"Inversión total registrada: US$ {cartera.CalcularInversionTotal()} millones");
            Console.WriteLine($"Cantidad total de proyectos: {cartera.ContarProyectos()}");
        }
    }
}