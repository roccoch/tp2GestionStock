using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;


class Program
{
    static Sucursal sucursalCentro = new Sucursal(1, "Centro");
    static Sucursal sucursalNorte = new Sucursal(2, "Norte");

    static void Main(string[] args)
    {
        

        CargarProductosDesdeBD();

        Menu();
    }

    static void CargarProductosDesdeBD()
    {
        sucursalCentro.Inventario = CargarProductosPorSucursal(1);
        sucursalNorte.Inventario = CargarProductosPorSucursal(2);
        Console.WriteLine(" productos cargados desde MySQL.");
    }

    static List<Producto> CargarProductosPorSucursal(int idSucursal)
    {
        var productos = new List<Producto>();

        using (var conn = bdHelper.GetConnection())
        {
            conn.Open();
            string sql = @"
                SELECT p.*, 
                       t.Pulgadas, t.TipoPantalla,
                       h.CapacidadLitros, h.Tipo AS HTipo,
                       l.CargaKg, l.Tipo AS LTipo
                FROM Producto p
                LEFT JOIN Televisor t ON t.IdProducto = p.IdProducto
                LEFT JOIN Heladera h ON h.IdProducto = p.IdProducto
                LEFT JOIN Lavarropas l ON l.IdProducto = p.IdProducto
                WHERE p.IdSucursal = @idSuc";

            using (var cmd = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@idSuc", idSucursal);

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Producto p = CrearProductoDesdeReader(reader);
                        if (p != null)
                        {
                            p.IdProducto = Convert.ToInt32(reader["IdProducto"]);
                            p.Codigo = Convert.ToInt32(reader["Codigo"]);
                            p.Nombre = reader["Nombre"].ToString();
                            p.Precio = Convert.ToDecimal(reader["Precio"]);
                            p.StockDisponible = Convert.ToInt32(reader["Stock"]);
                            p.IdSucursal = idSucursal;
                            productos.Add(p);
                        }
                    }
                }
            }
        }
        return productos;
    }

    static Producto CrearProductoDesdeReader(MySqlDataReader reader)
    {
        string tipo = reader["TipoProducto"].ToString();

        if (tipo == "Televisor")
        {
            return new Televisors 
            { 
                Pulgadas = uint.Parse(reader["Pulgadas"].ToString()), 
                TipoDePantalla = reader["TipoPantalla"].ToString() 
            };
        }
        else if (tipo == "Heladera")
        {
            return new Heladera 
            { 
                CapacidadDeLitros = Convert.ToInt32(reader["CapacidadLitros"]), 
                Tipo = reader["HTipo"].ToString() 
            };
        }
        else if (tipo == "Lavarropas")
        {
            return new Lavarropas 
            { 
                Carga = Convert.ToDecimal(reader["CargaKg"]), 
                Tipo = reader["LTipo"].ToString() 
            };
        }
        return null;
    }

    // Your existing Menu() and MenuSucursal() methods...
    static void Menu()
    {
        bool exit = false;
        while (!exit)
        {
            Console.Clear();
            Console.WriteLine("\n╔══════════════════════════════════════╗");
            Console.WriteLine("║          SISTEMA DE VENTAS           ║");
            Console.WriteLine("╠══════════════════════════════════════╣");
            Console.WriteLine("║  [1] SUCURSAL CENTRO                 ║");
            Console.WriteLine("║  [2] SUCURSAL NORTE                  ║");
            Console.WriteLine("╚══════════════════════════════════════╝");
            Console.Write("seleccione una opcion: ");
            string opcion = Console.ReadLine();

            if (opcion == "1") MenuSucursal(sucursalCentro);
            else if (opcion == "2") MenuSucursal(sucursalNorte);
            else if (opcion == "3") exit = true;
        }
    }

    static void MenuSucursal(Sucursal s)
    {
        bool exit = false;
        while (!exit)
        {
            Console.Clear();
            Console.WriteLine($"\n Sucursal: {s.Nombre}");
            Console.WriteLine("1. Mostrar productos\n2. Realizar una venta\n3. Volver");
            string opcion = Console.ReadLine();

            if (opcion == "1")
            {
                foreach (var p in s.Inventario) Console.WriteLine(p.Info());
            }
            else if (opcion == "2")
            {
                Console.Write("Código producto: ");
                int codigo = int.Parse(Console.ReadLine());
                Console.Write("Cantidad: ");
                int cant = int.Parse(Console.ReadLine());

                RegistrarVentaConTransaccion(s.Id, codigo, cant);
                // Refresh stock
                s.Inventario = CargarProductosPorSucursal(s.Id);
            }
            else if (opcion == "3")
            {
                exit = true;
            }
        }
    }

    static void RegistrarVentaConTransaccion(int idSucursal, int codigo, int cantidad)
    {
        using (var conn = bdHelper.GetConnection())
        {
            conn.Open();
            using (var transaction = conn.BeginTransaction())
            {
                try
                {
       
                    string sqlVenta = "INSERT INTO Venta (IdSucursal) VALUES (@idSuc); SELECT LAST_INSERT_ID();";
                    int idVenta;
                    using (var cmd = new MySqlCommand(sqlVenta, conn, transaction))
                    {
                        cmd.Parameters.AddWithValue("@idSuc", idSucursal);
                        idVenta = Convert.ToInt32(cmd.ExecuteScalar());
                    }

       
                    string sqlProd = "SELECT IdProducto, Precio FROM Producto WHERE Codigo = @cod AND IdSucursal = @suc";
                    int idProducto; decimal precio;
                    using (var cmd = new MySqlCommand(sqlProd, conn, transaction))
                    {
                        cmd.Parameters.AddWithValue("@cod", codigo);
                        cmd.Parameters.AddWithValue("@suc", idSucursal);
                        using (var reader = cmd.ExecuteReader())
                        {
                            if (!reader.Read()) throw new Exception("Producto no encontrado");
                            idProducto = Convert.ToInt32(reader["IdProducto"]);
                            precio = Convert.ToDecimal(reader["Precio"]);
                        }
                    }

                    string sqlDetalle = "INSERT INTO DetalleVenta (IdVenta, IdProducto, Cantidad, PrecioUnitario) VALUES (@venta, @prod, @cant, @precio)";
                    using (var cmd = new MySqlCommand(sqlDetalle, conn, transaction))
                    {
                        cmd.Parameters.AddWithValue("@venta", idVenta);
                        cmd.Parameters.AddWithValue("@prod", idProducto);
                        cmd.Parameters.AddWithValue("@cant", cantidad);
                        cmd.Parameters.AddWithValue("@precio", precio);
                        cmd.ExecuteNonQuery();
                    }

                    // 4. Update Stock
                    string sqlStock = "UPDATE Producto SET Stock = Stock - @cant WHERE IdProducto = @prod";
                    using (var cmd = new MySqlCommand(sqlStock, conn, transaction))
                    {
                        cmd.Parameters.AddWithValue("@cant", cantidad);
                        cmd.Parameters.AddWithValue("@prod", idProducto);
                        cmd.ExecuteNonQuery();
                    }

                    transaction.Commit();
                    Console.WriteLine($"venta registrada exitosamente.");
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    Console.WriteLine($" error en transaccion: {ex.Message}");
                }
            }
        }
    }
}