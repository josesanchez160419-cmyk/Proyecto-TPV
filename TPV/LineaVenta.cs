public class LineaVenta
{
    public Producto? Producto { get; set; }
    public decimal Cantidad { get; set; }
    public decimal Subtotal
    {
        get 
        { 
            return Producto != null ? Producto.Precio* Cantidad : 0m;
        }
    }
    public LineaVenta(Producto producto, decimal cantidad)
    {
        Producto = producto;
        Cantidad = cantidad;
    }
}



