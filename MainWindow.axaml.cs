using Avalonia.Controls;
using Avalonia.Interactivity;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;


namespace BaseComputadoras;

public partial class MainWindow : Window
{
    string connStr = "server=127.0.0.1;port=3306;user=root;password=1234;database=computadoras";


    public MainWindow()
    {
        InitializeComponent();
        IdBox.IsVisible = false;

        AccionBox.SelectedIndex = 0;
        AccionBox.SelectionChanged += CambiarCamposVisibles;
        EjecutarBtn.Click += EjecutarAccion;
    }

    private void CambiarCamposVisibles(object? sender, SelectionChangedEventArgs e)
    {
        string accion = (AccionBox.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "";

        IdBox.IsVisible = accion == "Buscar por ID" || accion == "Actualizar";
        NombreBox.IsVisible = accion is "Agregar" or "Buscar por Nombre" or "Actualizar";
        RamBox.IsVisible = accion is "Agregar" or "Buscar por RAM" or "Actualizar";
        DiscoBox.IsVisible = accion is "Agregar" or "Buscar por Disco" or "Actualizar";
        FuncionaBox.IsVisible = accion is "Agregar" or "Buscar por Funciona" or "Actualizar";

    }

    private void EjecutarAccion(object? sender, RoutedEventArgs e)
    {
        ResultadosBox.ItemsSource = new List<string>();

        string accion = (AccionBox.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "";
 // Verificación y manejo de campos numéricos
    if (!int.TryParse(IdBox.Text, out int id) && !string.IsNullOrWhiteSpace(IdBox.Text))
    {
        return; // Si la conversión de IdBox.Text falla y no es vacío, salimos del método
    }

    // Si no hay valor, establecemos un valor por defecto (por ejemplo, -1 para indicar valor no válido)
    id = string.IsNullOrWhiteSpace(IdBox.Text) ? -1 : id;

    if (!int.TryParse(RamBox.Text, out int ram) && !string.IsNullOrWhiteSpace(RamBox.Text))
    {
        return; // Si la conversión de RamBox.Text falla y no es vacío, salimos del método
    }

    ram = string.IsNullOrWhiteSpace(RamBox.Text) ? 0 : ram; // Valor predeterminado 0 si está vacío

    if (!int.TryParse(DiscoBox.Text, out int disco) && !string.IsNullOrWhiteSpace(DiscoBox.Text))
    {
        return; // Si la conversión de DiscoBox.Text falla y no es vacío, salimos del método
    }

    disco = string.IsNullOrWhiteSpace(DiscoBox.Text) ? 0 : disco;




        bool funciona = FuncionaBox.Text?.Trim().ToLower() switch
        {
            "true" or "1" or "si" or "sí" => true,
            _ => false
        };

        using var con = new MySqlConnection(connStr);
        con.Open();

        switch (accion)
        {
            case "Agregar":
                if (string.IsNullOrWhiteSpace(NombreBox.Text))
                    return;

                var add = new MySqlCommand(
                    "INSERT INTO computadoras (nombre, ram, disco, funciona) VALUES (@n,@r,@d,@f)", con);

                add.Parameters.AddWithValue("@n", NombreBox.Text);
                add.Parameters.AddWithValue("@r", ram);
                add.Parameters.AddWithValue("@d", disco);
                add.Parameters.AddWithValue("@f", funciona);
                add.ExecuteNonQuery();
                break;

            case "Buscar por ID":
                Buscar(con, "id", id);
                break;

            case "Buscar por Nombre":
                BuscarLike(con, "nombre", NombreBox.Text ?? "");
                break;

            case "Buscar por RAM":
                Buscar(con, "ram", ram);
                break;

            case "Buscar por Disco":
                Buscar(con, "disco", disco);
                break;

            case "Buscar por Funciona":
                Buscar(con, "funciona", funciona ? 1 : 0);
                break;

            case "Actualizar":
                var upd = new MySqlCommand(
                    "UPDATE computadoras SET nombre=@n, ram=@r, disco=@d, funciona=@f WHERE id=@id",
                    con);

                upd.Parameters.AddWithValue("@n", NombreBox.Text);
                upd.Parameters.AddWithValue("@r", ram);
                upd.Parameters.AddWithValue("@d", disco);
                upd.Parameters.AddWithValue("@f", funciona);
                upd.Parameters.AddWithValue("@id", id);
                upd.ExecuteNonQuery();
                break;
        }
    }

    void Buscar(MySqlConnection con, string campo, object valor)
    {
        var cmd = new MySqlCommand(
            $"SELECT * FROM computadoras WHERE {campo}=@v", con);
        cmd.Parameters.AddWithValue("@v", valor);

        MostrarResultados(cmd);
    }

    void BuscarLike(MySqlConnection con, string campo, string texto)
    {
        var cmd = new MySqlCommand(
            $"SELECT * FROM computadoras WHERE {campo} LIKE @v", con);
        cmd.Parameters.AddWithValue("@v", $"{texto}%");

        MostrarResultados(cmd);
    }

    void MostrarResultados(MySqlCommand cmd)
    {
        using var rd = cmd.ExecuteReader();
        var lista = new List<string>();

        while (rd.Read())
        {
            lista.Add(
                $"ID={rd["id"]} Nombre={rd["nombre"]} RAM={rd["ram"]} Disco={rd["disco"]} Funciona={rd["funciona"]}");
        }

        ResultadosBox.ItemsSource = lista;
    }
}
