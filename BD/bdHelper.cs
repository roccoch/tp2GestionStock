using MySql.Data.MySqlClient;
using System;

public static class bdHelper
{
    private static string connectionString = "Server=localhost;Database=ElectrodomesticosDB;User ID=root;Password=root;";

    public static MySqlConnection GetConnection()
    {
        return new MySqlConnection(connectionString);
    }
}