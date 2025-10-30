using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace EcuacionCuadratica
{
    public class Ecuacion
    {
        private double a;
        private double b;
        private double c;

        public Ecuacion(double a, double b, double c)
        {
            this.a = a;
            this.b = b;
            this.c = c;
        }

        private double CalcularDiscriminante()
        {
            return (b * b) - (4 * a * c);
        }

        public string CalcularRaices()
        {
            double discriminante = CalcularDiscriminante();

            if (discriminante > 0)
            {
                double x1 = (-b + Math.Sqrt(discriminante)) / (2 * a);
                double x2 = (-b - Math.Sqrt(discriminante)) / (2 * a);
                return $"Las raíces son reales y distintas:\n\nx₁ = {x1}\nx₂ = {x2}";
            }
            else if (discriminante == 0)
            {
                double x = -b / (2 * a);
                return $"Las raíces son reales e iguales:\n\nx = {x}";
            }
            else
            {
                double parteReal = -b / (2 * a);
                double parteImaginaria = Math.Sqrt(-discriminante) / (2 * a);
                return $"Las raíces son complejas:\n\nx₁ = {parteReal} + {parteImaginaria}i\nx₂ = {parteReal} - {parteImaginaria}i";
            }
        }
    }
}
