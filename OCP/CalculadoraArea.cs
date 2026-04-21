using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OCP {
    internal class CalculadoraArea {
        public static double TotalArea(Object[] arrRectangles) {
            double area = 0;
            foreach (var objl in arrRectangles) {
                if (objl is Rectangulo) {
                    area += ((Rectangulo)objl).Altura * ((Rectangulo)objl).Ancho;
                } else if (objl is Circulo) {
                    area += Math.PI*((Circulo)objl).Radio * ((Circulo)objl).Radio;
                }
            }
            return area;

        }
        public static double TotalAreaOCP(Figura[] arrFig) {
            double area = 0;
            foreach (var objl in arrFig) {
                area += objl.Area();
            }
            return area;
        }
    }
}
