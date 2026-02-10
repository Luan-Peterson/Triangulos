// using ex_polimorfismo;

// Cachorro cachorro = new Cachorro();
// cachorro.Nome = "ahn";
// cachorro.Rugido();

// using ex_polimorfismo;

// ContaBancaria contaBancaria = new ContaBancaria();
// contaBancaria.ValidarSaldo();

using ex_polimorfismo;

TrianguloX trianguloX = new TrianguloX();



Console.WriteLine("Entre com as medidas do triangulo X");
Console.WriteLine("insira o lado A do TA");
trianguloX.A = double.Parse(Console.ReadLine());
Console.WriteLine("insira o lado B do TA");
trianguloX.B = double.Parse(Console.ReadLine());
Console.WriteLine("insira o lado C do TA");
trianguloX.C = double.Parse(Console.ReadLine());



TrianguloX trianguloX1 = new TrianguloX();

Console.WriteLine("Entre com as medidas do triangulo Y");
Console.WriteLine("insira o lado A do  TB");
trianguloX1.A = double.Parse(Console.ReadLine());
Console.WriteLine("insira o lado B  do TB");
trianguloX1.B = double.Parse(Console.ReadLine());
Console.WriteLine("insira o lado C do TB");
trianguloX1.C = double.Parse(Console.ReadLine());



Console.WriteLine("a area do triangulo X é: " + trianguloX.Area().ToString("F2"));
Console.WriteLine("a area do triangulo Y é: " + trianguloX1.Area().ToString("F2"));


if (trianguloX.Area() > trianguloX1.Area())
{
    Console.WriteLine($"a area do triangulo X é maior que triangulo Y");
}
else if (trianguloX.Area() == trianguloX1.Area())
{
    Console.WriteLine("ambos os triangulos tem a mesma area");
}
else
{
     Console.WriteLine($"a area do triangulo Y é maior que triangulo X");
}
