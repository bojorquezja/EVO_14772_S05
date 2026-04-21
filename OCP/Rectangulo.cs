using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OCP {
    internal class Rectangulo : Figura{
        public Rectangulo(double altura, double ancho) {
            Altura = altura;
            Ancho = ancho;
        }

        public double Altura { get; set; }
        public double Ancho { get; set; }

        public double Area() {
            return Altura * Ancho;
        }
    }
}
