using ColaAtencion.Models;

Queue<Persona> colaPersonas = new Queue<Persona>();

bool continuar = true;
int siguienteId = 1;

while (continuar){
    Console.WriteLine();
    Console.WriteLine("====================================");
    Console.WriteLine("         COLA DE ATENCIÓN");
    Console.WriteLine("====================================");
    Console.WriteLine();
    Console.WriteLine("1. Registrar persona");
    Console.WriteLine("2. Atender siguiente persona");
    Console.WriteLine("3. Mostrar cantidad de pendientes");
    Console.WriteLine("4. Mostrar siguiente persona");
    Console.WriteLine("5. Mostrar cola completa");
    Console.WriteLine("6. Salir");
    Console.WriteLine();

    Console.Write("Seleccione una opción: ");
    string? opcion = Console.ReadLine();

    Console.WriteLine();

    switch (opcion){
        case "1":
            RegistrarPersona(colaPersonas, siguienteId);
            siguienteId++;
            break;

        case "2":
            AtenderPersona(colaPersonas);
            break;

        case "3":
            MostrarPendientes(colaPersonas);
            break;

        case "4":
            MostrarSiguiente(colaPersonas);
            break;

        case "5":
            MostrarCola(colaPersonas);
            break;

        case "6":
            continuar = false;
            Console.WriteLine("Programa finalizado correctamente.");
            break;

        default:
            Console.WriteLine("Opción no válida.");
            break;
    }
}

static void RegistrarPersona(Queue<Persona> colaPersonas, int id){
    Console.Write("Ingrese el nombre de la persona: ");

    string? nombre = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(nombre)){
        Console.WriteLine("El nombre no puede estar vacío.");
        return;
    }

    Persona persona = new Persona(id, nombre.Trim());
    colaPersonas.Enqueue(persona);

    Console.WriteLine($"Persona registrada correctamente. Turno: {persona.Id}");
}

static void AtenderPersona(Queue<Persona> colaPersonas){
    if (colaPersonas.Count == 0){
        Console.WriteLine("No existen personas pendientes por atender.");
        return;
    }

    Persona personaAtendida = colaPersonas.Dequeue();

    Console.WriteLine($"Atendiendo a: {personaAtendida.Nombre}");

    Console.WriteLine($"Turno: {personaAtendida.Id}");
}

static void MostrarPendientes(Queue<Persona> colaPersonas){
    Console.WriteLine($"Personas pendientes: {colaPersonas.Count}");
}

static void MostrarSiguiente(Queue<Persona> colaPersonas){
    if (colaPersonas.Count == 0){
        Console.WriteLine("No existen personas pendientes.");
        return;
    }

    Persona siguientePersona = colaPersonas.Peek();

    Console.WriteLine($"Siguiente persona: {siguientePersona.Nombre}");

    Console.WriteLine($"Turno: {siguientePersona.Id}");
}

static void MostrarCola(Queue<Persona> colaPersonas){
    if (colaPersonas.Count == 0){
        Console.WriteLine("La cola está vacía.");
        return;
    }

    Console.WriteLine("Personas en espera:");
    Console.WriteLine();

    foreach (Persona persona in colaPersonas){
        Console.WriteLine($"Turno {persona.Id}: {persona.Nombre}");
    }
}