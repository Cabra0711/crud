int option;
double calificacion;
double calificacion2;
double calificacion3;

while (true)
{
    Console.Write(@"
-- Centro de Entrenamiento Técnico ---
1. Nivel 1: Suma y validación numérica
2.Nivel 2: Cálculo y condicionales
3.Nivel 3: Manipulación de Cadenas
4.Nivel 4: Operaciones Lógicas (Calculadora)
5.Nivel 5: Análisis Numérico (Listas de enteros)
6.Nivel 6: Gestión de Tareas (Listas de cadenas)
7.Nivel 7: Arreglos y Búsqueda
8.Nivel 8: Programación Orientada a Objetos (Clases)
9.Nivel 9: CRUD de Objetos (Listas de objetos
10.Salir
INGRESE UNA OPCION PARA CONTINUAR 1/10: ");

    if (!int.TryParse(Console.ReadLine(), out option))
    {
        Console.WriteLine("Ingrese un valor valido");
    }

    switch (option)
    {
        case 1:
            Console.Write(@"
----BIENVENIDO AL NIVEL 1 ----
DAME UN NUMERO ENTERO: ");
            int number;
            int.TryParse(Console.ReadLine(), out number);
            Console.Write(@"
--------
DAME UN NUMERO ENTERO: ");
            int number2;
            int.TryParse(Console.ReadLine(), out number2);
            int resultado = number+number2;
            Console.WriteLine($"El resultado de tus numeros es: {resultado}");
            
            Console.WriteLine("FELICIDADES HAZ PASADO EL NIVEL 1!!");
            break;

        case 2:
            Console.Write(@"
----BIENVENIDO AL NIVEL 2 ----
DAME UNA CALIFICACION DEL 1 AL 5 (1/3):
");
            double.TryParse(Console.ReadLine(), out  calificacion);
            Console.WriteLine("DAME UNA CALIFICACION DEL 1 AL 5 (2/3):");
            double.TryParse(Console.ReadLine(), out calificacion2);
            Console.WriteLine("DAME UNA CALIFICACION DEL 1 AL 5 (3/3):");
            double.TryParse(Console.ReadLine(), out calificacion3);
            
            double result = calificacion + calificacion2 + calificacion3;
            double avg = result / 3;
            if (avg <= 2.9)
            {
                Console.WriteLine($"TU PROMEDIO ES {avg} BAJO ESTAS REPROBADO");
            }else if (avg > 2.9 && avg <= 4 )
            {
                Console.WriteLine($"TU PROMEDIO ES {avg} MEDIO ESTAS APROBADO");
            }
            else
            {
                Console.WriteLine($"TU PROMEDIO ES {avg} SOBRESALIENTE");
            }

            Console.WriteLine("FELICIDADES HAZ PASADO EL NIVEL 2!!");
            break;
        
            
        
    }
};

