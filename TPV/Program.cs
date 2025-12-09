class TPV {

    static void Main(string[] args)
    {
        List<Producto> inventario = new List<Producto>();
        InicializarInventario(inventario);
        Ticket ticketActual = new Ticket();
        bool continuar = true;
        while (continuar)
        {
            
            Console.WriteLine("=== TPV FRUTERÍA EUROPA ===");
            Console.WriteLine("1. Ver lista de productos");
            Console.WriteLine("2. Añadir producto al ticket");
            Console.WriteLine("3. Ver Ticket actual");
            Console.WriteLine("4. Eliminar artículo del ticket"); 
            Console.WriteLine("5. Cobrar y Finalizar");
            Console.WriteLine("6. Salir");
            Console.Write("Selecciona una opción: ");

            string? opcion = Console.ReadLine();

            try
            {
                switch (opcion)
                {
                    case "1":
                        MostrarInventario(inventario);
                        break;

                    case "2":
                        ProcesarVenta(inventario, ticketActual);
                        break;

                    case "3":
                        ticketActual.ImprimirTicket();
                        Console.WriteLine("\nPulsa una tecla para continuar...");
                        Console.ReadKey();
                        break;

                    case "4":
                        GestionarDevolucion(ticketActual);
                        break;

                    case "5":
                        if (ticketActual.lineaVentas.Count > 0)
                        {
                            ProcesarCobro(ticketActual);
                            
                            ticketActual = new Ticket();
                        }
                        else
                        {
                            Console.WriteLine("El ticket está vacío.");
                            Console.WriteLine("Pulse una tecla para volver al menú.");
                            Console.ReadKey();
                        }
                        break;

                    case "6":
                        continuar = false;
                        break;

                    default:
                        Console.WriteLine("Opción no reconocida.");
                        break;
                }
            }
            catch (FormatException)
            {
                Console.WriteLine("Introduce un número.");
                Console.WriteLine("Pulsa una tecla para volver al menú");
                Console.ReadKey();
            }
            catch (Exception ex) 
            {
                Console.WriteLine($"ERROR INESPERADO: {ex.Message}");
                Console.ReadKey();
            }
        }
    }

    static void InicializarInventario(List<Producto> lista)
    {
        lista.Add(new Producto(1, "Manzana", 1.50m, TipoMedida.Kilo));
        lista.Add(new Producto(2, "Plátano", 2.35m, TipoMedida.Kilo));
        lista.Add(new Producto(3, "Bolsa Plástico", 0.10m, TipoMedida.Unidad));
        lista.Add(new Producto(4, "Aguacate", 5.59m, TipoMedida.Kilo));
        lista.Add(new Producto(5, "Kiwi", 4.55m, TipoMedida.Kilo));
        lista.Add(new Producto(6, "Nectarina", 2.99m, TipoMedida.Kilo));
        lista.Add(new Producto(7, "Limón murciano", 2.42m, TipoMedida.Kilo));
        lista.Add(new Producto(8, "Fresa", 7.95m, TipoMedida.Kilo));
        lista.Add(new Producto(9, "Uva", 3.99m, TipoMedida.Kilo));
        lista.Add(new Producto(10, "Tomate", 2.89m, TipoMedida.Kilo));
    }

    static void MostrarInventario(List<Producto> lista)
    {
        Console.WriteLine("\n--- INVENTARIO ---");
        foreach (var p in lista)
        {
            Console.WriteLine(p.ToString());
        }
        Console.WriteLine("\nPulsa una tecla para volver al menú.");
        Console.ReadKey();
    }

    static void ProcesarVenta(List<Producto> inventario, Ticket ticket)
    {
        Console.Write("Introduce el ID del producto: ");
        int id = int.Parse(Console.ReadLine());

        
        Producto? productoEncontrado = inventario.Find(p => p.Id == id);

        if (productoEncontrado != null)
        {
            Console.Write($"Cantidad ({productoEncontrado.Tipo}): ");
            decimal cantidad = decimal.Parse(Console.ReadLine());

            if (cantidad <= 0) throw new Exception("La cantidad debe ser positiva.");

            ticket.AgregarProducto(productoEncontrado, cantidad);
            Console.WriteLine("Producto añadido.");
        }
        else
        {
            Console.WriteLine("No disponemos de ese producto.");
        }
        
    }

    static void ProcesarCobro(Ticket ticket)
    {
        ticket.ImprimirTicket();
        Console.Write("\nImporte entregado por el cliente: ");
        decimal entregado = decimal.Parse(Console.ReadLine());

        if (entregado >= ticket.TotalGeneral)
        {
            decimal cambio = entregado - ticket.TotalGeneral;
            Console.WriteLine($"Cambio a devolver: {cambio:C}");
            Console.WriteLine("¡Gracias por su compra!");
        }
        else
        {
            Console.WriteLine("Error: Importe insuficiente.");
        }
        Console.ReadKey();
    }
    static void GestionarDevolucion(Ticket ticket)
    {
        Console.Clear();
        Console.WriteLine("--- GESTIONAR DEVOLUCIÓN ---");

        if (ticket.lineaVentas.Count == 0)
        {
            Console.WriteLine("El ticket está vacío.");
            Console.ReadKey();
            return;
        }

        ticket.ImprimirTicket();
        Console.WriteLine("----------------------------");

        Console.Write("Introduce el ID del producto a modificar: ");
        if (int.TryParse(Console.ReadLine(), out int id))
        {
          
            LineaVenta? linea = ticket.lineaVentas.Find(l => l.Producto?.Id == id);

            if (linea != null)
            {
                Console.WriteLine($"\nSeleccionado: {linea.Producto?.Nombre}");
                Console.WriteLine($"Cantidad actual: {linea.Cantidad}");
                Console.Write("¿Qué cantidad deseas quitar? ");

                if (decimal.TryParse(Console.ReadLine(), out decimal cantidad))
                {
                    if (cantidad > 0)
                    {
                        
                        string resultado = ticket.RestarCantidadProducto(id, cantidad);
                        Console.WriteLine(resultado);
                    }
                    else
                    {
                        Console.WriteLine("La cantidad debe ser positiva.");
                    }
                }
                else
                {
                    Console.WriteLine("Cantidad no válida.");
                }
            }
            else
            {
                Console.WriteLine("Ese ID no está en el ticket.");
            }
        }
        else
        {
            Console.WriteLine("ID inválido.");
        }

        Console.WriteLine("\nPulsa una tecla para continuar...");
        Console.ReadKey();
    }
}