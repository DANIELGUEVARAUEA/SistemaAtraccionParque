using System;
using System.Collections.Generic;

// Espacio de nombres donde se encuentra el sistema de la atracción
namespace AtraccionParque
{

    // Clase Persona: representa a cada usuario que ingresa a la fila
    class Persona
    {
        // Número de asiento asignado al usuario
        public int Numero { get; set; }

        // Nombre del usuario
        public string Nombre { get; set; }


        // Constructor de la clase Persona
        // Permite crear un objeto con número de asiento y nombre
        public Persona(int numero, string nombre)
        {
            Numero = numero;
            Nombre = nombre;
        }


        // Método que permite mostrar la información del usuario
        // Se sobrescribe ToString para presentar los datos de forma clara
        public override string ToString()
        {
            return $"Asiento {Numero}: {Nombre}";
        }
    }



    // Clase ColaAtraccion: administra la fila de usuarios
    // Utiliza una estructura Queue basada en FIFO
    // (First In, First Out: primero en entrar, primero en salir)
    class ColaAtraccion
    {

        // Declaración de una cola donde se almacenan los objetos Persona
        private Queue<Persona> cola;


        // Capacidad máxima de la atracción
        private int capacidad = 30;



        // Constructor de la clase ColaAtraccion
        // Inicializa la cola vacía
        public ColaAtraccion()
        {
            cola = new Queue<Persona>();
        }



        // Método encargado de agregar personas a la cola
        public void AgregarPersona(string nombre)
        {

            // Verifica que todavía existan asientos disponibles
            if (cola.Count < capacidad)
            {

                // Crea un nuevo objeto Persona
                // El número de asiento corresponde a la posición dentro de la cola
                Persona persona = new Persona(
                    cola.Count + 1,
                    nombre
                );


                // Enqueue agrega un elemento al final de la cola
                // Mantiene el orden de llegada de los usuarios
                cola.Enqueue(persona);


                // Mensaje indicando que el registro fue exitoso
                Console.WriteLine(
                    "Persona asignada correctamente"
                );

            }
            else
            {

                // Mensaje mostrado cuando los 30 asientos están ocupados
                Console.WriteLine(
                    "La atracción está llena"
                );

            }
        }



        // Método utilizado para generar un reporte
        // Permite visualizar los elementos almacenados en la cola
        public void MostrarReporte()
        {

            // Título del reporte
            Console.WriteLine("\n--- REPORTE DE ASIENTOS ---");


            // Recorre todos los elementos existentes en la cola
            // utilizando un ciclo foreach
            foreach(Persona p in cola)
            {

                // Muestra la información de cada usuario registrado
                Console.WriteLine(p);

            }


            // Muestra la cantidad de asientos utilizados
            Console.WriteLine(
                $"Total ocupados: {cola.Count}/30"
            );
        }
    }




    // Clase principal donde inicia la ejecución del programa
    class Program
    {

        // Método Main: punto de entrada del sistema
        static void Main(string[] args)
        {


            // Creación del objeto atracción
            // Inicializa la cola de usuarios
            ColaAtraccion atraccion =
                new ColaAtraccion();



            // Ciclo que simula el ingreso de 30 personas
            for(int i = 1; i <= 30; i++)
            {

                // Se agregan usuarios automáticamente a la cola
                atraccion.AgregarPersona(
                    "Usuario " + i
                );

            }



            // Llama al método encargado de mostrar el reporte final
            atraccion.MostrarReporte();



            // Mantiene la consola abierta hasta que el usuario presione una tecla
            Console.ReadKey();

        }
    }
}
