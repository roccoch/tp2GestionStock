public abstract class Producto
{
    public int IdProducto { get; set; }
    public int Codigo { get; set; }
    public string Nombre { get; set; }
    public decimal Precio { get; set; }
    public int StockDisponible { get; set; }
    public int IdSucursal { get; set; }
    public abstract decimal CalcularPrecioFinal();
    public abstract string Info();

}


public class Heladera : Producto
{
    public int CapacidadDeLitros{get;set;}
    public string Tipo{get;set;}

    public override decimal CalcularPrecioFinal(){
         return Precio * 1.21m;
    
    }
    public override string Info(){
        return $"{Nombre} de {CapacidadDeLitros} litros - Stock: {StockDisponible}";    }
}

public class Televisors : Producto
{
    public uint Pulgadas{get;set;}
    public string TipoDePantalla{get;set;}
    
    public override decimal CalcularPrecioFinal(){
        return Precio * 1.22223m;
    }
    
    public override string Info(){
    return $"{Nombre} de {Pulgadas} pulgadas - Tipo de pantalla: {TipoDePantalla} - Stock: {StockDisponible}";    }

}


public class Lavarropas : Producto
{
    public decimal Carga{get;set;}
    public string Tipo{get;set;}

    public override decimal CalcularPrecioFinal()
    {
        return Precio * 1.21m;
    }
    
    public override string Info(){
    return $"{Nombre} de {Carga} kilos de carga - Tecnologia: {Tipo} - Stock: {StockDisponible}";    }
}