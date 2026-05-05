// SECCIÓN A - PREGUNTAS CONCEPTUALES

// Pregunta 1: Modificadores de acceso
// Respuesta: a) private solo es accesible dentro de la clase; protected también es accesible en las subclases

// Pregunta 2: Clase abstracta sin implementación
// Respuesta: c) La subclase también debe declararse como abstract, o el compilador da error

// Pregunta 3: Herencia en C#
// Respuesta: c) Solo una clase base (herencia simple)

// Pregunta 4: virtual vs abstract
// Respuesta: a) virtual tiene implementación y permite override; abstract no tiene cuerpo y lo exige

// Pregunta 5: Interfaces múltiples
// Respuesta: c) Ilimitadas - una clase puede firmar tantos contratos como necesite

// Pregunta 6: Operadores
// Respuesta: b) Verifica si un objeto es de cierto tipo o implementa una interfaz en tiempo de ejecución

// Pregunta 7: Instanciar clase abstracta
// Respuesta: d) Error de compilación - las clases abstractas no pueden instanciarse directamente

// Pregunta 8: Polimorfismo en acción
// Respuesta: b) El de Alumno, porque el objeto real en memoria es un Alumno

// Pregunta 9: Encapsulamiento
// Respuesta: b) Solo la misma clase puede acceder a edad directamente

// Pregunta 10: Constructor con : base()
// Respuesta: c) Llama al constructor de la clase padre pasando los parámetros, antes de ejecutar el cuerpo del constructor hijo

// SECCIÓN B - ANALIZAR EL CÓDIGO

// B1. Clase abstracta y polimorfismo
// ¿Qué imprime?:
// Color: rojo - Area: 78.5
// Color: azul - Area: 16
// Explicá por qué: Porque la clase base 'Figura' tiene un método Mostrar() que invoca al método abstracto Area()
// Gracias al polimorfismo, cada objeto invoca su propia sobreescritura (override) del método Area()

// B2. Lista polimórfica con interfaz
// ¿Qué imprime?:
// Rex dice: Guau
// Misi dice: Miau
// Bobi dice: Guau
// ¿Podría existir un objeto Animal en la lista?
// ¿Por qué?:
// No, no podría
// La lista es de tipo List<ISonido>
// La clase base 'Animal' no implementa la interfaz 'ISonido' explícitamente en su declaración
// por lo que un objeto puramente de tipo 'Animal' no cumpliría el contrato necesario para entrar en la lista

// B3. virtual y override - polimorfismo de herencia
// ¿Qué imprime?:

// Ford: nafta
// Toyota: diesel
// Tesla: electrico

// ¿Qué pasaría si quitás override de Auto.TipoMotor()?:
// Si se quita el 'override', la clase 'Auto' estaría ocultando el método de la clase base en lugar de sobreescribirlo
// (lo que generaría un warning de compilación a menos que se use 'new')
// Como la variable v2 está declarada como tipo 'Vehiculo', al llamar a v2.TipoMotor()
// se ejecutaría el método de la clase base 'Vehiculo', devolviendo "nafta" en lugar de "diesel"

// SECCIÓN C - DETECTAR EL ERROR

// C1.
// ¿Cuál es el error?:
// En la clase Rectangulo, el método Calcular() intenta sobreescribir el método abstracto de la clase base Forma
// pero le falta la palabra clave 'override'
// ¿Cómo se corrige?:
/* public override double Calcular() 
{ 
    return Ancho * Alto; 
} 
*/

// C2.
// ¿Cuál es el error?:
// La clase CuentaCorriente intenta acceder y modificar la variable 'saldo' de CuentaBancaria directamente
// pero 'saldo' está definida como private
// ¿Cómo se corrige? (hay más de una forma válida):
// Cambiando el modificador de acceso de 'saldo' en la clase base a 'protected' para que las clases derivadas tengan acceso
// o utilizando una propiedad

/* class CuentaBancaria 
{ 
    protected decimal saldo;
    public CuentaBancaria(decimal saldoInicial) { saldo = saldoInicial; } 
    public decimal ObtenerSaldo() { return saldo; } 
} 
*/

// C3.
// ¿Cuál es el error?:
// La clase Documento declara que implementa la interfaz IGuardable, pero sólo implementa el método Guardar()
// Faltan Cargar() y EstaGuardado()
// ¿Qué necesita agregar Documento para compilar?:
// Implementar los métodos restantes de la interfaz
/* public void Cargar() 
{ 
    Console.WriteLine(Titulo + " cargado."); 
} 
public bool EstaGuardado() 
{ 
    return true;
} 
*/

// SECCIÓN D - COMPLETAR EL CÓDIGO
using System;
using System.Collections.Generic;

// SECCIÓN D1
public class Persona
{
    public string Nombre { get; set; }
    public int Edad { get; set; }

    public Persona(string nombre, int edad)
    {
        Nombre = nombre;
        Edad = edad;
    }

    public virtual void Saludar()
    {
        Console.WriteLine("Hola, soy " + Nombre + ", tengo " + Edad + " años.");
    }
}

public class Estudiante : Persona
{
    public string Carrera { get; set; }

    public Estudiante(string nombre, int edad, string carrera) : base(nombre, edad)
    {
        Carrera = carrera;
    }

    public override void Saludar()
    {
        Console.WriteLine("Soy " + Nombre + ", estudiante de " + Carrera + ".");
    }
}

// SECCIÓN D2
public interface ICalculable
{
    double Calcular();
    string Descripcion();
}

public class Circulo : ICalculable
{
    public double Radio { get; private set; }

    public Circulo(double radio)
    {
        Radio = radio;
    }

    public double Calcular()
    {
        return 3.14 * Radio * Radio;
    }

    public string Descripcion()
    {
        return "Circulo de radio " + Radio;
    }
}

// SECCIÓN E - IMPLEMENTACIÓN PRÁCTICA

public abstract class Animal
{
    public string Nombre { get; private set; }
    public string Especie { get; private set; }

    public Animal(string nombre, string especie)
    {
        Nombre = nombre;
        Especie = especie;
    }

    public abstract void Hablar();

    public virtual void Descripcion()
    {
        Console.WriteLine($"Soy {Nombre}, un {Especie}.");
    }
}

public interface IVacunable
{
    bool EstaVacunado { get; }
    void Vacunar(string vacuna);
}

public interface IEntrenable
{
    int NivelEntrenamiento { get; }
    void Entrenar(string ejercicio);
}

public class Perro : Animal, IVacunable, IEntrenable
{
    public bool EstaVacunado { get; private set; }
    public int NivelEntrenamiento { get; private set; }

    public Perro(string nombre) : base(nombre, "Perro")
    {
        EstaVacunado = false;
        NivelEntrenamiento = 0;
    }

    public override void Hablar()
    {
        Console.WriteLine($"{Nombre} dice: ¡Guau!");
    }

    public void Vacunar(string vacuna)
    {
        EstaVacunado = true;
        Console.WriteLine($"{Nombre} ha recibido la vacuna: {vacuna}.");
    }

    public void Entrenar(string ejercicio)
    {
        NivelEntrenamiento++;
        Console.WriteLine($"{Nombre} practicó {ejercicio}. Nivel de entrenamiento: {NivelEntrenamiento}.");
    }
}

public class Gato : Animal, IVacunable
{
    public bool EstaVacunado { get; private set; }

    public Gato(string nombre) : base(nombre, "Gato")
    {
        EstaVacunado = false;
    }

    public override void Hablar()
    {
        Console.WriteLine($"{Nombre} dice: ¡Miau!");
    }

    public void Vacunar(string vacuna)
    {
        EstaVacunado = true;
        Console.WriteLine($"{Nombre} ha recibido la vacuna: {vacuna}.");
    }
}

// 4. Clase Veterinaria
public class Veterinaria
{
    private List<Animal> pacientes = new List<Animal>();

    public void AgregarAnimal(Animal a)
    {
        pacientes.Add(a);
        Console.WriteLine($"\n[+] {a.Nombre} agregado a la veterinaria.");
    }

    public void MostrarPacientes()
    {
        Console.WriteLine("\n--- LISTA DE PACIENTES ---");
        if (pacientes.Count == 0)
        {
            Console.WriteLine("No hay pacientes registrados en la veterinaria.");
        }
        else
        {
            foreach (var paciente in pacientes)
            {
                paciente.Descripcion();
                paciente.Hablar();
            }
        }
        Console.WriteLine("--------------------------\n");
    }

    public void VacunarTodos(string vacuna)
    {
        Console.WriteLine($"\n--- APLICANDO VACUNA: {vacuna} ---");
        if (pacientes.Count == 0)
        {
            Console.WriteLine("No hay pacientes para vacunar.");
            return;
        }

        foreach (var paciente in pacientes)
        {
            if (paciente is IVacunable animalVacunable)
            {
                animalVacunable.Vacunar(vacuna);
            }
            else
            {
                Console.WriteLine($"{paciente.Nombre} no puede ser vacunado.");
            }
        }
    }
}

class Program
{
    // Variables globales (estáticas) para mantener el estado de la Veterinaria y sus animales en el menú
    static Veterinaria miVeterinaria = new Veterinaria();
    static Perro perro1 = new Perro("Firulais");
    static Gato gato1 = new Gato("Michi");
    static Perro perro2 = new Perro("Rex");
    static bool animalesAgregados = false; // Control para no duplicar los ingresos

    static void Main(string[] args)
    {
        bool salir = false;

        while (!salir)
        {
            Console.Clear();
            Console.WriteLine("=====================================================");
            Console.WriteLine("             GUÍA DE EJERCITACIÓN - MENÚ             ");
            Console.WriteLine("=====================================================");
            Console.WriteLine("1. Ejecutar Sección D1 (Persona y Estudiante)");
            Console.WriteLine("2. Ejecutar Sección D2 (Interfaz Círculo)");
            Console.WriteLine("3. Sección E: Ingresar Animales a la Veterinaria");
            Console.WriteLine("4. Sección E: Mostrar Pacientes de la Veterinaria");
            Console.WriteLine("5. Sección E: Entrenar Perros");
            Console.WriteLine("6. Sección E: Vacunar a todos los animales");
            Console.WriteLine("7. Salir                                             ");
            Console.WriteLine("=====================================================");
            Console.Write("Seleccione una opción: ");

            string opcion = Console.ReadLine();
            Console.Clear();

            switch (opcion)
            {
                case "1":
                    EjecutarSeccionD1();
                    break;
                case "2":
                    EjecutarSeccionD2();
                    break;
                case "3":
                    AgregarAnimales();
                    break;
                case "4":
                    Console.WriteLine("=== SECCIÓN E: MOSTRAR PACIENTES ===");
                    miVeterinaria.MostrarPacientes();
                    break;
                case "5":
                    EntrenarPerros();
                    break;
                case "6":
                    Console.WriteLine("=== SECCIÓN E: VACUNACIÓN MASIVA ===");
                    miVeterinaria.VacunarTodos("Antirrábica");
                    break;
                case "7":
                    salir = true;
                    Console.WriteLine("Cerrando el programa.");
                    break;
                default:
                    Console.WriteLine("Opción no válida. Por favor, intente nuevamente.");
                    break;
            }

            if (!salir)
            {
                Console.WriteLine("\nPresione ENTER para volver al menú...");
                Console.ReadLine();
            }
        }
    }

    static void EjecutarSeccionD1()
    {
        Console.WriteLine("=== SECCIÓN D1: PERSONA Y ESTUDIANTE ===\n");
        Estudiante estudiante = new Estudiante("Juan", 22, "Programación");
        estudiante.Saludar();
    }

    static void EjecutarSeccionD2()
    {
        Console.WriteLine("=== SECCIÓN D2: ICALCULABLE Y CIRCULO ===\n");
        ICalculable figura = new Circulo(5);
        Console.WriteLine(figura.Descripcion() + " - Area: " + figura.Calcular());
    }

    static void AgregarAnimales()
    {
        Console.WriteLine("=== SECCIÓN E: INGRESAR ANIMALES ===");
        if (!animalesAgregados)
        {
            miVeterinaria.AgregarAnimal(perro1);
            miVeterinaria.AgregarAnimal(gato1);
            miVeterinaria.AgregarAnimal(perro2);
            animalesAgregados = true;
        }
        else
        {
            Console.WriteLine("\nLos animales ya han sido ingresados previamente a la clínica.");
        }
    }

    static void EntrenarPerros()
    {
        Console.WriteLine("=== SECCIÓN E: ENTRENAMIENTO CANINO ===");
        perro1.Entrenar("Dar la pata");
        perro2.Entrenar("Sentarse");
    }
}