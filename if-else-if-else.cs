// Librería principal de C#
using System;

// Clase principal del programa
class OperadoresIncremento
{
    // Método principal
    static void Main(string[] args)
    {
        // =========================================
        // OPERADORES DE ASIGNACIÓN
        // =========================================

        // Variable inicial
        int numero = 10;

        // Muestra el valor original
        Console.WriteLine("Valor inicial: " + numero);

        // += suma un valor y lo guarda en la misma variable
        // Es igual a: numero = numero + 5;
        numero += 5;

        Console.WriteLine("Despues de += 5: " + numero);

        // -= resta un valor
        // Es igual a: numero = numero - 3;
        numero -= 3;

        Console.WriteLine("Despues de -= 3: " + numero);

        // *= multiplica el valor
        // Es igual a: numero = numero * 2;
        numero *= 2;

        Console.WriteLine("Despues de *= 2: " + numero);

        // /= divide el valor
        // Es igual a: numero = numero / 4;
        numero /= 4;

        Console.WriteLine("Despues de /= 4: " + numero);

        // %= obtiene el residuo de una división
        // Es igual a: numero = numero % 3;
        numero %= 3;

        Console.WriteLine("Despues de %= 3: " + numero);



        // =========================================
        // PREFIJO Y SUFIJO
        // =========================================

        // Reiniciamos la variable
        int x = 5;

        Console.WriteLine("\nValor inicial de x: " + x);

        // -----------------------------------------
        // SUFIJO x++
        // -----------------------------------------
        // Primero usa el valor
        // Luego aumenta 1

        Console.WriteLine("Usando x++: " + x++);

        // Aquí ya aumentó
        Console.WriteLine("Valor despues de x++: " + x);



        // -----------------------------------------
        // PREFIJO ++x
        // -----------------------------------------
        // Primero aumenta 1
        // Luego usa el valor

        Console.WriteLine("Usando ++x: " + ++x);

        // El valor ya está aumentado
        Console.WriteLine("Valor despues de ++x: " + x);



        // =========================================
        // DECREMENTOS
        // =========================================

        int y = 10;

        Console.WriteLine("\nValor inicial de y: " + y);

        // -----------------------------------------
        // SUFIJO y--
        // -----------------------------------------
        // Primero muestra el valor
        // Luego resta 1

        Console.WriteLine("Usando y--: " + y--);

        // Aquí ya se redujo
        Console.WriteLine("Valor despues de y--: " + y);



        // -----------------------------------------
        // PREFIJO --y
        // -----------------------------------------
        // Primero resta 1
        // Luego muestra el valor

        Console.WriteLine("Usando --y: " + --y);

        // Valor final
        Console.WriteLine("Valor despues de --y: " + y);



        // =========================================
        // EJEMPLO MÁS VISUAL
        // =========================================

        int puntos = 0;

        Console.WriteLine("\nPuntos iniciales: " + puntos);

        // Suma 10 puntos
        puntos += 10;

        Console.WriteLine("Ganaste 10 puntos: " + puntos);

        // Duplica los puntos
        puntos *= 2;

        Console.WriteLine("Puntos duplicados: " + puntos);

        // Pierde 5 puntos
        puntos -= 5;

        Console.WriteLine("Pierdes 5 puntos: " + puntos);



        // Espera una tecla antes de cerrar
        Console.ReadKey();
    }
}