public class Ticket
{
    public List<LineaVenta> lineaVentas;
    public DateTime Fecha { get; set; }
    public decimal TotalGeneral { get; set; }

    public Ticket()
    {
        {
            lineaVentas = new List<LineaVenta>(); 
            Fecha = DateTime.Now;            
            TotalGeneral = 0m;
        }
    }
    public void AgregarProducto(Producto producto, decimal cantidad)
    {
        LineaVenta nuevaLinea = new LineaVenta(producto, cantidad);
        lineaVentas.Add(nuevaLinea);

        
        CalcularTotal();
    }
    public void CalcularTotal()
    {
        TotalGeneral = 0m;
        foreach (LineaVenta linea in lineaVentas)
        {
            TotalGeneral += linea.Subtotal;
        }
    }
    public void ImprimirTicket()
    {
        Console.WriteLine($"--- TICKET ({Fecha}) ---");
        foreach (var linea in lineaVentas)
        {
            
            Console.WriteLine($"{linea?.Producto?.Id} {linea?.Producto?.Nombre} x {linea?.Cantidad} {linea?.Producto?.Tipo} = {linea?.Subtotal:C}");
        }
        Console.WriteLine($"-------------------------");
        Console.WriteLine($"TOTAL: {TotalGeneral:C}");
    }


    public string RestarCantidadProducto(int idProducto, decimal cantidadARestar)
    {
       
        LineaVenta? linea = lineaVentas.Find(l => l.Producto?.Id == idProducto);

        if (linea == null) return "Producto no encontrado en el ticket.";

      
        if (cantidadARestar >= linea.Cantidad)
        {
           
            lineaVentas.Remove(linea);
            CalcularTotal();
            return "Línea eliminada completamente del ticket.";
        }
        else
        {
           
            linea.Cantidad -= cantidadARestar;

           
            CalcularTotal();
            return $"Cantidad actualizada. Quedan {linea.Cantidad} de {linea.Producto?.Nombre}";
        }
    }
}
