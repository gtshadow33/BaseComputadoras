using Avalonia.Controls;
using Avalonia.Interactivity;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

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

    private async void EjecutarAccion(object? sender, RoutedEventArgs e)
    {
        ResultadosBox.ItemsSource = new List<string>();
        string accion = (AccionBox.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "";

        int.TryParse(IdBox.Text, out int id);
        int.TryParse(RamBox.Text, out int ram);
        int.TryParse(DiscoBox.Text, out int disco);

        bool funciona = FuncionaBox.Text?.Trim().ToLower() switch
        {
            "true" or "1" or "si" or "sí" => true,
            "false" or "0" or "no" => false,
            _ => false
        };



        if (accion == "Agregar" || accion == "Actualizar")
        {
            if (string.IsNullOrWhiteSpace(NombreBox.Text))
            {
                await Mensaje("El nombre es obligatorio.");
                return;
            }

            if (string.IsNullOrWhiteSpace(RamBox.Text))
            {
                await Mensaje("La RAM es obligatoria.");
                return;
            }

            if (string.IsNullOrWhiteSpace(DiscoBox.Text))
            {
                await Mensaje("El disco es obligatorio.");
                return;
            }

            if (string.IsNullOrWhiteSpace(FuncionaBox.Text))
            {
                await Mensaje("Debe especificar si funciona.");
                return;
            }
        }

        if (accion == "Actualizar" || accion == "Buscar por ID")
        {
            if (string.IsNullOrWhiteSpace(IdBox.Text))
            {
                await Mensaje("El ID es obligatorio.");
                return;
            }
        }

        if (accion == "Buscar por Nombre")
        {
            if (string.IsNullOrWhiteSpace(NombreBox.Text))
            {
                await Mensaje("Debe ingresar un nombre para buscar.");
                return;
            }
        }

        if (accion == "Buscar por RAM")
        {
            if (string.IsNullOrWhiteSpace(RamBox.Text))
            {
                await Mensaje("Debe ingresar una cantidad de RAM.");
                return;
            }
        }

        if (accion == "Buscar por Disco")
        {
            if (string.IsNullOrWhiteSpace(DiscoBox.Text))
            {
                await Mensaje("Debe ingresar un tamaño de disco.");
                return;
            }
        }

        // ------------------------------

        using var con = new MySqlConnection(connStr);
        con.Open();

        switch (accion)
        {
            case "Agregar":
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
                    "UPDATE computadoras SET nombre=@n, ram=@r, disco=@d, funciona=@f WHERE id=@id", con);

                upd.Parameters.AddWithValue("@n", NombreBox.Text);
                upd.Parameters.AddWithValue("@r", ram);
                upd.Parameters.AddWithValue("@d", disco);
                upd.Parameters.AddWithValue("@f", funciona);
                upd.Parameters.AddWithValue("@id", id);
                upd.ExecuteNonQuery();
                break;
        }
    }

    // ------------------------------
    // MÉTODOS AUXILIARES
    // ------------------------------

    async Task Mensaje(string texto)
    {
        var ventana = new Window
        {
            Width = 300,
            Height = 150,
            Content = new TextBlock
            {
                Text = texto,
                HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center,
                VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center
            }
        };

        await ventana.ShowDialog(this);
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
