using System;
using System.Collections.Generic;

class Program
{
    static List<Dictionary<string,string>> canchas = new List<Dictionary<string,string>>();
    static List<Dictionary<string,string>> clientes = new List<Dictionary<string,string>>();
    static List<Dictionary<string,string>> reservas = new List<Dictionary<string,string>>();

    static void Main()
    {
        int op=0;
        do
        {
            Console.Clear();
            Console.WriteLine("=== CONTROL DE RESERVAS DE CANCHAS ===");
            Console.WriteLine("1. Agregar cancha");
            Console.WriteLine("2. Agregar cliente");
            Console.WriteLine("3. Crear reserva");
            Console.WriteLine("4. Buscar reserva");
            Console.WriteLine("5. Modificar reserva");
            Console.WriteLine("6. Cancelar reserva");
            Console.WriteLine("7. Listar canchas");
            Console.WriteLine("8. Listar clientes");
            Console.WriteLine("9. Listar reservas");
            Console.WriteLine("10. Salir");
            Console.Write("Opción: ");

            try
            {
                op=int.Parse(Console.ReadLine());

                switch(op)
                {
                    case 1: AgregarCancha(); break;
                    case 2: AgregarCliente(); break;
                    case 3: CrearReserva(); break;
                    case 4: BuscarReserva(); break;
                    case 5: ModificarReserva(); break;
                    case 6: CancelarReserva(); break;
                    case 7: Listar(canchas,"Canchas"); break;
                    case 8: Listar(clientes,"Clientes"); break;
                    case 9: Listar(reservas,"Reservas"); break;
                    case 10: Console.WriteLine("Hasta luego."); break;
                    default: Console.WriteLine("Opción inválida."); Pausa(); break;
                }
            }
            catch
            {
                Console.WriteLine("Debe ingresar un número.");
                Pausa();
            }

        }while(op!=10);
    }

    static void AgregarCancha()
    {
        Console.Clear();
        var c=new Dictionary<string,string>();

        Console.Write("Código: ");
        c["Codigo"]=Console.ReadLine();

        foreach(var x in canchas)
        {
            if(x["Codigo"]==c["Codigo"])
            {
                Console.WriteLine("Ese código ya existe.");
                Pausa();
                return;
            }
        }

        Console.Write("Nombre: ");
        c["Nombre"]=Console.ReadLine();

        Console.Write("Tipo (Fútbol, Baloncesto, etc.): ");
        c["Tipo"]=Console.ReadLine();

        canchas.Add(c);
        Console.WriteLine("Cancha agregada.");
        Pausa();
    }

    static void AgregarCliente()
    {
        Console.Clear();
        var c=new Dictionary<string,string>();

        Console.Write("Cédula: ");
        c["Cedula"]=Console.ReadLine();

        foreach(var x in clientes)
        {
            if(x["Cedula"]==c["Cedula"])
            {
                Console.WriteLine("Cliente ya registrado.");
                Pausa();
                return;
            }
        }

        Console.Write("Nombre: ");
        c["Nombre"]=Console.ReadLine();

        Console.Write("Teléfono: ");
        c["Telefono"]=Console.ReadLine();

        clientes.Add(c);
        Console.WriteLine("Cliente agregado.");
        Pausa();
    }

    static void CrearReserva()
    {
        Console.Clear();

        Console.Write("Código de cancha: ");
        string cancha=Console.ReadLine();

        Console.Write("Cédula del cliente: ");
        string cedula=Console.ReadLine();

        bool exCancha=false, exCliente=false;

        foreach(var c in canchas)
            if(c["Codigo"]==cancha) exCancha=true;

        foreach(var c in clientes)
            if(c["Cedula"]==cedula) exCliente=true;

        if(!exCancha){ Console.WriteLine("Cancha no existe."); Pausa(); return; }
        if(!exCliente){ Console.WriteLine("Cliente no existe."); Pausa(); return; }

        Console.Write("Fecha (dd/mm/aaaa): ");
        string fecha=Console.ReadLine();

        Console.Write("Horario (Ej. 18:00-19:00): ");
        string horario=Console.ReadLine();

        foreach(var r in reservas)
        {
            if(r["Cancha"]==cancha && r["Fecha"]==fecha && r["Horario"]==horario)
            {
                Console.WriteLine("La cancha ya está reservada para ese horario.");
                Pausa();
                return;
            }
        }

        var reserva=new Dictionary<string,string>();
        reserva["Cancha"]=cancha;
        reserva["Cedula"]=cedula;
        reserva["Fecha"]=fecha;
        reserva["Horario"]=horario;

        reservas.Add(reserva);

        Console.WriteLine("Reserva creada.");
        Pausa();
    }

    static void BuscarReserva()
    {
        Console.Clear();
        Console.Write("Buscar por cédula del cliente: ");
        string cedula=Console.ReadLine();
        bool enc=false;

        foreach(var r in reservas)
        {
            if(r["Cedula"]==cedula)
            {
                Console.WriteLine("---------------------");
                foreach(var d in r)
                    Console.WriteLine($"{d.Key}: {d.Value}");
                enc=true;
            }
        }

        if(!enc)
            Console.WriteLine("No se encontraron reservas.");

        Pausa();
    }

    static void ModificarReserva()
    {
        Console.Clear();
        Console.Write("Cédula del cliente: ");
        string cedula=Console.ReadLine();

        foreach(var r in reservas)
        {
            if(r["Cedula"]==cedula)
            {
                Console.Write("Nueva fecha: ");
                string fecha=Console.ReadLine();

                Console.Write("Nuevo horario: ");
                string horario=Console.ReadLine();

                foreach(var otra in reservas)
                {
                    if(otra!=r && otra["Cancha"]==r["Cancha"] &&
                       otra["Fecha"]==fecha && otra["Horario"]==horario)
                    {
                        Console.WriteLine("Ese horario ya está ocupado.");
                        Pausa();
                        return;
                    }
                }

                r["Fecha"]=fecha;
                r["Horario"]=horario;

                Console.WriteLine("Reserva modificada.");
                Pausa();
                return;
            }
        }

        Console.WriteLine("Reserva no encontrada.");
        Pausa();
    }

    static void CancelarReserva()
    {
        Console.Clear();
        Console.Write("Cédula del cliente: ");
        string cedula=Console.ReadLine();

        for(int i=0;i<reservas.Count;i++)
        {
            if(reservas[i]["Cedula"]==cedula)
            {
                reservas.RemoveAt(i);
                Console.WriteLine("Reserva cancelada.");
                Pausa();
                return;
            }
        }

        Console.WriteLine("Reserva no encontrada.");
        Pausa();
    }

    static void Listar(List<Dictionary<string,string>> lista,string titulo)
    {
        Console.Clear();
        Console.WriteLine("=== "+titulo+" ===");

        if(lista.Count==0)
        {
            Console.WriteLine("No hay registros.");
        }
        else
        {
            foreach(var item in lista)
            {
                Console.WriteLine("------------------------");
                foreach(var dato in item)
                    Console.WriteLine($"{dato.Key}: {dato.Value}");
            }
        }

        Pausa();
    }

    static void Pausa()
    {
        Console.WriteLine("\nPresione una tecla para continuar...");
        Console.ReadKey();
    }
}
