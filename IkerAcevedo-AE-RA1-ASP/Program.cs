

// clase abstracta 
using Microsoft.Win32;
using System;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.ConstrainedExecution;
using System.Runtime.InteropServices;

// Clase base: Contenido
public abstract class Contenido
{
    // Propieda automatica porque no tiene campo privado ni lógica adicional.
    public string Titulo { get; set; }


    double duracion;

    // Propiedad no automática porque usa un campo privado y lógica de validación
    public double Duracion
    {
        get => duracion;
        set => duracion = value  <= 0.0 ? 1.0 : value;
    }

    // Constructor protegido: usado por las subclases.
    protected Contenido(string titulo, double duracion)
    {
        Titulo = titulo;
        Duracion = duracion;
    }

    // Metodos abstracto que se implementaran en el las clases hijas
    public abstract double ObtenerTasaComprension();

    public abstract void Describir();

    public abstract void Reproducir();  
}

// Clase intermedia ContenidoVisual, extiende de contenido
// Añade resolucion de pantalla
public abstract class ContenidoVisual : Contenido
{
    // Propieda automatica porque no tiene campo privado ni lógica adicional.
    public string ResolucionDePantalla {  get; set; }

    // Constructor protegido: usado por las subclases.
    protected ContenidoVisual(string titulo, double duracion, string resolucionDePantalla) : base(titulo, duracion)
    {
       ResolucionDePantalla = resolucionDePantalla;
    }

    // Metodo que viene de la clase padre y le hacemos override para conseguir lo que nos pide
    public override double ObtenerTasaComprension()
    {
        // control para si es 4k que sea 0.6 y si no 0.9
        if(ResolucionDePantalla == "4K")
        {
            return 0.6;
        }
        else
        {
            return 0.9;
        }

        }
    }

// Clase intermedia ContenidoAuditivo, extiende de contenido
// Añade Britate
public abstract class ContenidoAuditivo : Contenido
{
    // Propieda automatica porque no tiene campo privado ni lógica adicional.
    public int Britate { get; set; }


    // Constructor protegido: usado por las subclases.
    protected ContenidoAuditivo(string titulo, double duracion, int britate) : base(titulo, duracion)
    {
       Britate = britate;
    }

    // Metodo que viene de la clase padre y le hacemos override para conseguir lo que nos pide
    public override double ObtenerTasaComprension() => 1.0 - (Britate / 500);
    
}

// Clase pelicula, que extiende de ContenidoVisual
public class Pelicula : ContenidoVisual
{
    // atributo director
    string _director;
    // propiedad no automatica, con validacion  porque usa un campo privado y lógica de validación
    public string Director { get => _director; set => _director = (value.Length > 5.0) ? "Desconocido" : value; }
   

    // Constructor de la clase hija, implementa el constructor base
    public Pelicula (string titulo, double duracion, string resolucionDePantalla, string director) : base (titulo, duracion, resolucionDePantalla)
    {
        _director = director;
    }
    // metodo sobreescrito en el que describo la pelicula, su titulo y duracion
    public override void Describir()
    {
        Console.WriteLine($"Pelicula: {Titulo} ({Duracion} minutos)");
    }
    // metodo sobreescrito en el que reproduzco la pelicula, su titulo, resolucion de pantalla, el director 
    // la tasa de comprension y el titulo al final otra vez
    public override void Reproducir()
    {
        Console.WriteLine($" * * * INICIO DE LA PELICULA {Titulo} * * *");
        Console.WriteLine($"[INFO] CARGANDO COMPONENTES VISUALES, RESOLUCION DE LA PELI {ResolucionDePantalla}...");
        if(Duracion < 60)
        {
            Console.WriteLine("--> Es un cortometraje");
        }
        Console.WriteLine($"[INFO]DIRECTOR: {_director}");
        Console.WriteLine($"[INFO] TASA DE COMPRENSIÓN REPORTADA: {ObtenerTasaComprension()}");
        Console.WriteLine($" * * * REPRODUCCION FINALIZADA {Titulo} * * *");
        Console.WriteLine();
    }
}


// Clase Cancion, que extiende de ContenidoAuditivo
public class Cancion : ContenidoAuditivo
{
    // Propieda automatica porque no tiene campo privado ni lógica adicional.
    public string Licencia  {get; set; }

    // Constructor de la clase hija, implementa el constructor base
    public Cancion(string titulo, double duracion, int bitrate, string licencia) : base(titulo, duracion, bitrate)
    {
        Licencia = licencia;
    }

    // metodo sobreescrito en el que describo la cancion, su titulo y duracion
    public override void Describir()
    {
        Console.WriteLine($"Cancion: {Titulo} ({Duracion} minutos)");
    }

    // metodo sobreescrito en el que reproduzco la cancion, su titulo, Britate
    // la tasa de comprension y el titulo al final otra vez
    public override void Reproducir()
    {
        Console.WriteLine($" * * * INICIO DE LA CANCION {Titulo} * * *");
        Console.WriteLine($"[INFO] BRITATE UTILIZADO: {Britate} kbps ...");
        Console.WriteLine("ADVERTENCIA!! PAGO DE ROYALTIES APLICADO");
        Console.WriteLine($"[INFO] TASA DE COMPRENSIÓN REPORTADA: {ObtenerTasaComprension()}");
        Console.WriteLine($" * * * REPRODUCCION FINALIZADA {Titulo} * * *");
        Console.WriteLine();


    }
}
/*
//Programa principal(consola)
-Lista polimórfica List<Contenido>
   - Menú: 
          1) Ver Catálogo");
          2) Reproducir un contenido de catálogo");
          3) Salir");
*/
public class Biblioteca
{
    public static List<Contenido> lista = new List<Contenido>();

    public static void Main()
    {
        // llamada de metodo para registrar los contenidos
        RegistrarContenidos(lista);

        // while true para el menú
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("MENÚ");
            Console.WriteLine("1) Ver Catálogo");
            Console.WriteLine("2) Reproducir un contenido de catálogo");
            Console.WriteLine("3) Salir");
            Console.Write("Elige (1-3): ");
            var opcion = Console.ReadLine()?.Trim();

            // switch para mostrar lo que elija el usuario del menú
            switch (opcion)
            {
                case "1": static void mostrarBiblioteca() => lista.ForEach(c => c.Describir());
                    mostrarBiblioteca();
                    break;
                case "2": static void ReproducirContenidos() => lista.ForEach(c => c.Reproducir());
                    //ReproducirContenidos();
                    ReproducirSeleccionado();
                    break;
                case "3":
                    Console.WriteLine("Saliendo de la biblioteca, Hasta pronto!...");
                    return;

                default: Console.WriteLine("Opcion no valida");
                    break;

            }
        }
    }

    // metodo para registrar las peliculas y canciones
    public static void RegistrarContenidos(List<Contenido> lista)
    {
        Pelicula pelicula1 = new Pelicula("Interestelar", 169, "4K", "Christopher Nolan");
        Pelicula pelicula2 = new Pelicula("Feast", 7, "480", "Patrick Osborne");
        Pelicula pelicula3 = new Pelicula("pepe", 180, "480", "Pep");
        Pelicula pelicula4 = new Pelicula("Iron Man", 140, "480", "Patrick Osborne");

        lista.Add(pelicula1);
        lista.Add(pelicula2);
        lista.Add(pelicula3);
        lista.Add(pelicula4);

        Cancion cancion1 = new Cancion("Bohemian Rapsody", 6, 320, "Protegida");
        Cancion cancion2 = new Cancion("The House of the Rising Sun", 6, 128, "Libre");
        Cancion cancion3 = new Cancion("Bilirrubina", 0.5, 320, "Protegida");
        Cancion cancion4 = new Cancion("La Bamba", 5, 128, "Libre");


        lista.Add(cancion1);
        lista.Add(cancion2);
        lista.Add(cancion3);
        lista.Add(cancion4);
    }

    // metodo para reproducir lo que el usuario seleccione
    public static void ReproducirSeleccionado()
    {
        //int contador = 0;
        bool reproducido = false;
        foreach (Contenido contenido in lista)
        {
            contenido.Describir();
        }

            Console.WriteLine("Dime que quieres reproducir: ");
            String eleccion = Console.ReadLine();
            foreach (Contenido contenido1 in lista)
            {
                if (eleccion.Equals(contenido1.Titulo.ToLower()))
                {
                contenido1.Reproducir();
                    reproducido = true;
                    break;
                }
            }
            if (!reproducido)
            {
            Console.WriteLine("Este contenido no esta en la lista");
            }
        }
    }














