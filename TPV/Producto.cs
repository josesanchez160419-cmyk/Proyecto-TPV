public enum TipoMedida { Unidad, Kilo }
public class Producto
{
    public int Id { get; set; }
    public string? Nombre { get; set; }
    public decimal Precio { get; set; }
    public TipoMedida Tipo { get; set; }
    public Producto(int id, string nombre, decimal precio, TipoMedida tipo)
    {
        Id = id;
        Nombre = nombre;
        Precio = precio;
        Tipo = tipo;
    }

    public override string ToString()
    {
        return $"{Id} - {Nombre} ({Precio:C} / {Tipo})";
    }
}