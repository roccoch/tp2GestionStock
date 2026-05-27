using System;
using System.Collections.Generic;

public class Sucursal
{
    public int Id { get; set; }
    public string Nombre { get; set; }
    public List<Producto> Inventario { get; set; } = new List<Producto>();

    public Sucursal(int id, string nombre)
    {
        Id = id;
        Nombre = nombre;
    }



    public void MostrarPreciosFinales()
    {
        Console.WriteLine($"\n precios en {Nombre}");
        foreach (var producto in Inventario)
        {
            decimal precioFinal = producto.CalcularPrecioFinal();
            Console.WriteLine($"{producto.Nombre} precio dinal: ${precioFinal}");
        }
    }




    public void AgregarProducto(Producto producto)
    {
        Inventario.Add(producto);
    }




    public bool RealizarVenta(int codigo, int cantidad)
    {
        Console.Clear();
        foreach (var producto in Inventario)
        {
            if (producto.Codigo == codigo)
            {
                if (producto.StockDisponible >= cantidad)
                {
                    producto.StockDisponible -= cantidad;
                    decimal total = producto.CalcularPrecioFinal() * cantidad;
                    Console.WriteLine($"venta realizada, total: ${total}");
                    return true;
                }
                else
                {
                    Console.WriteLine("stock insuficiente");
                    return false;
                }
            }
        }

        Console.WriteLine("producto no encontrado");
        return false;
    }
}