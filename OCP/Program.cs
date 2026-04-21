
using OCP;
/*
Rectangulo r1 = new Rectangulo(2,3);    //6
Circulo c1 = new Circulo(2);   //12.6,

Object[] lista = { r1, c1 };

Console.WriteLine(CalculadoraArea.TotalArea(lista));
*/

Rectangulo r1 = new Rectangulo(2, 3);    //6
Circulo c1 = new Circulo(2);   //12.6,
Triangulo t1 = new Triangulo(3, 4);   //6,

Figura[] lista = { r1, c1, t1 };

Console.WriteLine(CalculadoraArea.TotalAreaOCP(lista));