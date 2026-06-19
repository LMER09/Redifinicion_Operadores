using System;
public class Contador
{
    public int Valor { get; }
    public Contador(int v) => Valor = v;
    
    public static Contador operator + (Contador a, Contador b)
        => new Contador(a.Valor + b.Valor);

    public override string ToString()=> $"Contador({Valor})";

}
class program
{

    static void Main(string[] args)
    {

        Contador c1 = new Contador(10);
        Contador c2 = new Contador(5);
        Contador c3 = c1 + c2;    // Llama al operator +
        Console.WriteLine(c3);    // Imprime: Contador(15)
    }


}