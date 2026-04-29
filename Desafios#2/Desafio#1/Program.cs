using System; //Libreria
class Calculadora  //Clase Base
{
    public string Marca; //Atributos
    public string Serie;

    public Calculadora(string marca, string serie) //Constructor
    {
        Marca = marca;
        Serie = serie;
    }
    public double Sumar(double a, double b) //Metodos
    {
        return a + b;
    }
    public double Restar(double a, double b)
    {
        return a - b;
    }
    public double Multiplicar(double a, double b)
    {
        return a * b;
    }
    public double Dividir(double a, double b)
    {
        if (b == 0)
        {
            Console.WriteLine("Error: No se puede dividir entre cero");
            return 0;
        }
        return a / b;
    }
}
class CalculadoraCientifica : Calculadora //Subclase
{
    public CalculadoraCientifica(string marca, string serie) : base(marca, serie) //Constructor
    {

    }
    public double Potencia(double baseNum, double exponente) //Metodos
    {
        return Math.Pow(baseNum, exponente);
    }
    public double Raiz(double numero)
    {
        if (numero < 0)
        {
            Console.WriteLine("Error: No existe raíz cuadrada de un número negativo.");
            return 0;
        }
            return Math.Sqrt(numero);
    }
    public double Modulo(double a, double b)
    {
        return a % b;
    }
    public double Logaritmo(double numero)
    {
        if (numero <= 0)
        {
            Console.WriteLine("Error: El logaritmo solo existe para números mayores a cero.");
            return 0;
        }
            return Math.Log(numero);
    }
    class Program
    {
        static void Main(string[] args)
        { //Instancia de la Clase
            Console.WriteLine("---Calculadora---");
            Calculadora miCalculadora = new Calculadora("Casio", "FX-100");
            Console.WriteLine($"Marca: {miCalculadora.Marca} | Serie: {miCalculadora.Serie}");
            Console.WriteLine("Suma 10 + 5 = " + miCalculadora.Sumar (10,5));
            Console.WriteLine("Resta 10 - 5 = " + miCalculadora.Restar (10, 5));
            Console.WriteLine("Multiplicar 10 * 5 = " + miCalculadora.Multiplicar(10, 5));
            Console.WriteLine("Dividir 10 / 5 = " + miCalculadora.Dividir(10, 5));

            Console.WriteLine();

            Console.WriteLine("---Calculadora Cientifica---");
            CalculadoraCientifica calcCientifica = new CalculadoraCientifica("Texas", "TI-84");
            Console.WriteLine($"Marca: {calcCientifica.Marca} | Serie: {calcCientifica.Serie}");
            Console.WriteLine("Potencia 2 ^ 8 = " + calcCientifica.Potencia(2, 8));
            Console.WriteLine("Raiz de 144 = " + calcCientifica.Raiz(144));
            Console.WriteLine("Modulo 10 % 3 = " + calcCientifica.Modulo(10, 3));
            Console.WriteLine("Logaritmo de 100 = " + calcCientifica.Logaritmo(100));

        }
    }
}