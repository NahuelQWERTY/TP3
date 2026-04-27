/* 
EJERCICIOS
1. Declarar variables para nombre, edad, altura y ciudad.
2. Usar var para declarar 3 variables y verificar el tipo con GetType().
3. Declarar una variable bool esMayorDeEdad y asignarla.
4. Declarar una variable char con tu inicial.
5. Imprimir todas las variables con Console.WriteLine.
6. Usar interpolacion de cadena $"" para armar una frase.
7. Intentar asignar un string a un int y ver el error del compilador.
8. Declarar una variable sin asignar e intentar usarla (ver error).
*/
using System;
using System.Reflection;
class Program
{
    static void Main(string[] args)
    {   //1 
        string nombre = "Ciro";
        int edad = 18;
        double altura = 0.67;
        string ciudad = "Ecuatepec";

        //2
        var miNombre = "Nahuel";
        var miPlata = 0;
        var miDeuda = 6767676767.51;

        var tipoDeMiDeuda= miDeuda.GetType();
        var tipoDeMiNombre=miNombre.GetType();
        var tipoDeMiPlata=miPlata.GetType();

        //3 

        bool esMayorDeEdad = true;

        //4

        char inicial = 'C';
        //5

        Console.WriteLine(nombre);
        Console.WriteLine(edad);
        Console.WriteLine(altura);
        Console.WriteLine(ciudad);
        Console.WriteLine(miDeuda);
        Console.WriteLine(miNombre);
        Console.WriteLine(miPlata);
        Console.WriteLine(esMayorDeEdad);
        Console.WriteLine(inicial);

        //6 
        Console.WriteLine("Me llamo: "+nombre+ " mi edad es: "+ edad+ " y vivo en " + ciudad);

        //7 
        /*
        Error:
        tp3.cs(59,22): error CS0029: No se puede convertir implícitamente el tipo 'string' en 'int'

        int entero = "hola";
        */


        //8
        /*

        Error:
        tp3.cs(59,24): error CS1525: El término de la expresión ';' no es válido
        tp3.cs(59,25): error CS1002: Se esperaba ;
        
        int variable = ;
        Console.WriteLine(variable);
        Console.ReadKey();
        */    
    }


}




