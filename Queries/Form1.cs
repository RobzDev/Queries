namespace Queries
{

    using Microsoft.Data.SqlClient;
    using System.Data;

    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            LoadViews();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }


        private string connectionString = @"Server=localhost\SQLEXPRESS;Database=AdventureWorks2022;Trusted_Connection=True;TrustServerCertificate=True;";

        private readonly Dictionary<string, string> views = new Dictionary<string, string>()
        {
            { "Empleados por Estatus Marital", "dbo.EmpleadosPorEstatusMarital" },
            { "Ventas Totales por Producto", "dbo.VentasTotalesPorProducto" },
            { "Tiendas, Vendedores y Territorios", "dbo.TiendasVendedoresTerritorios" },
            { "Empleados, Horarios y Departamentos", "dbo.EmpleadosHorariosDepartamentos" },
            { "Compras sin Tarjeta de Crédito", "dbo.ComprasSinTarjetaCredito" },
            { "Top 10 Clientes con Más Compras", "dbo.Top10ClientesMasCompras" },
            { "Ventas por Método de Envío", "dbo.VentasPorMetodoEnvio" },
            { "Ventas por Subcategoría de Producto", "dbo.VentasPorSubcategoria" },
            { "Ventas por Territorio", "dbo.VentasPorTerritorio" },
            { "Ventas por Año y Mes", "dbo.VentasPorAñoYMes" }
        };

        private void LoadViews()
        {
            cbViewOption.Items.Clear();
            foreach (var item in views.Keys)
            {
                cbViewOption.Items.Add(item);
            }

            if (cbViewOption.Items.Count > 0)
                cbViewOption.SelectedIndex = 0;
        }

        // Evento: selección en ComboBox
        private void cbViewOption_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbViewOption.SelectedItem != null)
            {
                string prettyName = cbViewOption.SelectedItem.ToString();
                if (views.ContainsKey(prettyName))
                {
                    string viewName = views[prettyName]; // Nombre real de la vista
                    LoadData(viewName);
                }
            }
        }

        // Cargar datos de la vista seleccionada
        private void LoadData(string viewName)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = $"SELECT * FROM {viewName}";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dtgvViews.DataSource = dt;


                    // Ajustar columnas y filas automáticamente
                    dtgvViews.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                    dtgvViews.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
                    dtgvViews.AutoResizeColumns();
                    dtgvViews.AutoResizeRows();

                    dtgvViews.AlternatingRowsDefaultCellStyle.BackColor = Color.LightGray;

                    // Encabezados en negrita y centrados
                    dtgvViews.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                    dtgvViews.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

                    // Alinear texto de celdas al centro
                    dtgvViews.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;


                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar los datos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
