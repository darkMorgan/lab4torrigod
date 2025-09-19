using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Windows;
using System.Configuration;

namespace NeptunoApp
{
    public partial class MainWindow : Window
    {
        private string connectionString = ConfigurationManager.ConnectionStrings["cnNeptuno"].ConnectionString;

        public MainWindow()
        {
            InitializeComponent();
        }

        // 📌 Clase interna para Categoría
        public class Categoria
        {
            public int IdCategoria { get; set; }
            public string NombreCategoria { get; set; }
            public string Descripcion { get; set; }
        }

        // 📌 Clase interna para Proveedor
        public class Proveedor
        {
            public int IdProveedor { get; set; }
            public string NombreContacto { get; set; }
            public string Ciudad { get; set; }
        }

        // 📌 Clase interna para Producto
        public class Producto
        {
            public int IdProducto { get; set; }
            public string NombreProducto { get; set; }
            public decimal PrecioUnidad { get; set; }
            public int UnidadesEnExistencia { get; set; }
        }

        // 🔹 Método genérico para ejecutar SP con DataReader
        private List<T> EjecutarSP<T>(string nombreSP, Func<SqlDataReader, T> map, params SqlParameter[] parametros)
        {
            var lista = new List<T>();

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(nombreSP, conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    if (parametros != null && parametros.Length > 0)
                        cmd.Parameters.AddRange(parametros);

                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            lista.Add(map(reader));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }

            return lista;
        }

        // 🔹 Listar Categorías
        private void btnCategorias_Click(object sender, RoutedEventArgs e)
        {
            dgResultados.ItemsSource = EjecutarSP("sp_ListadoCategorias", reader =>
                new Categoria
                {
                    IdCategoria = reader.GetInt32(reader.GetOrdinal("idcategoria")),
                    NombreCategoria = reader.GetString(reader.GetOrdinal("nombrecategoria")),
                    Descripcion = reader.IsDBNull(reader.GetOrdinal("descripcion")) ? "" : reader.GetString(reader.GetOrdinal("descripcion"))
                });
        }

        // 🔹 Listar Proveedores
        private void btnProveedores_Click(object sender, RoutedEventArgs e)
        {
            dgResultados.ItemsSource = EjecutarSP("sp_ListadoProveedores", reader =>
                new Proveedor
                {
                    IdProveedor = reader.GetInt32(reader.GetOrdinal("idproveedor")),
                    NombreContacto = reader.GetString(reader.GetOrdinal("nombrecontacto")),
                    Ciudad = reader.GetString(reader.GetOrdinal("ciudad"))
                });
        }

        // 🔹 Listar Productos
        private void btnProductos_Click(object sender, RoutedEventArgs e)
        {
            dgResultados.ItemsSource = EjecutarSP("sp_ListadoProductos", reader =>
                new Producto
                {
                    IdProducto = reader.GetInt32(reader.GetOrdinal("idproducto")),
                    NombreProducto = reader.GetString(reader.GetOrdinal("nombreproducto")),
                    PrecioUnidad = reader.GetDecimal(reader.GetOrdinal("preciounidad")),
                    UnidadesEnExistencia = reader.GetInt16(reader.GetOrdinal("unidadesenexistencia"))
                });
        }

        // 🔹 Buscar proveedores (con parámetros)
        private void btnBuscarProveedor_Click(object sender, RoutedEventArgs e)
        {
            var p1 = new SqlParameter("@NombreContacto", SqlDbType.VarChar, 50) { Value = txtContacto.Text ?? "" };
            var p2 = new SqlParameter("@Ciudad", SqlDbType.VarChar, 50) { Value = txtCiudad.Text ?? "" };

            dgResultados.ItemsSource = EjecutarSP("sp_BuscarProveedores", reader =>
                new Proveedor
                {
                    IdProveedor = reader.GetInt32(reader.GetOrdinal("idproveedor")),
                    NombreContacto = reader.GetString(reader.GetOrdinal("nombrecontacto")),
                    Ciudad = reader.GetString(reader.GetOrdinal("ciudad"))
                }, p1, p2);
        }
    }
}
