using System;
using System.Drawing;
using System.Windows.Forms;

namespace MesaDePartesDigital
{
    public partial class Form1 : Form
    {
        // Controles para ingresar la información del expediente.
        private TextBox txtDNI;
        private TextBox txtNombres;
        private TextBox txtApellidos;
        private TextBox txtCorreo;
        private TextBox txtCelular;
        private TextBox txtAsunto;
        private TextBox txtBuscarCodigo;

        // Controles de la interfaz.
        private Button btnRegistrar;
        private Button btnBuscar;
        private Button btnOrdenar;
        private Button btnPruebas;
        private Button btnLimpiar;

        private DataGridView dgvExpedientes;
        private Label lblEstado;

        // Arreglo que almacena los expedientes del sistema.
        private Expediente[] expedientes;

        // Cantidad actual de expedientes registrados.
        private int cantidadExpedientes;

        public Form1()
        {
            InitializeComponent();

            // Configuración general de la ventana.
            ConfigurarFormulario();

            // Construcción de la interfaz.
            CrearInterfaz();

            // Carga los expedientes almacenados.
            CargarDatosIniciales();
        }

        // Carga los expedientes guardados previamente.
        private void CargarDatosIniciales()
        {
            string error = "";

            expedientes = Almacenamiento.CargarExpedientes(
                out cantidadExpedientes,
                out error);

            // Verifica si ocurrió un problema durante la carga.
            if (error != "")
            {
                MessageBox.Show(
                    error,
                    "Error de carga",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }

            // Muestra los expedientes recuperados.
            ActualizarTabla();

            lblEstado.Text = "Expedientes cargados: "
                + cantidadExpedientes;
        }

        // Actualiza la tabla con los expedientes del arreglo.
        private void ActualizarTabla()
        {
            // Limpia los registros que actualmente muestra la tabla.
            dgvExpedientes.Rows.Clear();

            // Recorre los expedientes almacenados.
            for (int i = 0; i < cantidadExpedientes; i++)
            {
                // Agrega los datos del expediente a la tabla.
                dgvExpedientes.Rows.Add(
                    expedientes[i].Codigo,
                    expedientes[i].DNI,
                    expedientes[i].Nombres,
                    expedientes[i].Apellidos,
                    expedientes[i].Correo,
                    expedientes[i].Celular,
                    expedientes[i].Asunto,
                    expedientes[i].FechaRegistro);
            }
        }

        // Configura las propiedades principales del formulario.
        private void ConfigurarFormulario()
        {
            this.Text = "Mesa de Partes Digital";
            this.Size = new Size(1200, 750);
            this.MinimumSize = new Size(1000, 650);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(245, 247, 250);
            this.Font = new Font("Segoe UI", 10);
        }

        // Construye todos los elementos visuales.
        private void CrearInterfaz()
        {
            // Panel principal.
            Panel panelPrincipal = new Panel();
            panelPrincipal.Dock = DockStyle.Fill;
            panelPrincipal.Padding = new Padding(20);
            panelPrincipal.BackColor = Color.FromArgb(245, 247, 250);

            // Encabezado.
            Panel panelEncabezado = CrearEncabezado();

            // Contenedor del contenido.
            TableLayoutPanel panelContenido = new TableLayoutPanel();
            panelContenido.Dock = DockStyle.Fill;
            panelContenido.ColumnCount = 2;
            panelContenido.RowCount = 1;
            panelContenido.Padding = new Padding(0, 15, 0, 0);

            panelContenido.ColumnStyles.Add(
                new ColumnStyle(SizeType.Absolute, 350));

            panelContenido.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100));

            // Panel de registro.
            Panel panelRegistro = CrearPanelRegistro();

            // Panel de consulta y tabla.
            Panel panelConsulta = CrearPanelConsulta();

            panelContenido.Controls.Add(panelRegistro, 0, 0);
            panelContenido.Controls.Add(panelConsulta, 1, 0);

            // Distribución vertical.
            TableLayoutPanel distribucion = new TableLayoutPanel();
            distribucion.Dock = DockStyle.Fill;
            distribucion.ColumnCount = 1;
            distribucion.RowCount = 2;

            distribucion.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 110));

            distribucion.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100));

            distribucion.Controls.Add(panelEncabezado, 0, 0);
            distribucion.Controls.Add(panelContenido, 0, 1);

            panelPrincipal.Controls.Add(distribucion);

            this.Controls.Add(panelPrincipal);
        }

        // Crea el encabezado de la aplicación.
        private Panel CrearEncabezado()
        {
            Panel panel = new Panel();
            panel.Dock = DockStyle.Fill;
            panel.BackColor = Color.FromArgb(31, 78, 121);
            panel.Padding = new Padding(20);

            Label lblTitulo = new Label();
            lblTitulo.Text = "MESA DE PARTES DIGITAL";
            lblTitulo.Font = new Font("Segoe UI", 22, FontStyle.Bold);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.AutoSize = true;
            lblTitulo.Location = new Point(20, 15);

            Label lblSubtitulo = new Label();
            lblSubtitulo.Text =
                "Sistema de registro y gestión de expedientes";
            lblSubtitulo.Font = new Font("Segoe UI", 11);
            lblSubtitulo.ForeColor = Color.FromArgb(220, 230, 240);
            lblSubtitulo.AutoSize = true;
            lblSubtitulo.Location = new Point(22, 60);

            panel.Controls.Add(lblTitulo);
            panel.Controls.Add(lblSubtitulo);

            return panel;
        }

        // Crea el panel para registrar un expediente.
        private Panel CrearPanelRegistro()
        {
            Panel panel = CrearPanelBase();
            panel.Dock = DockStyle.Fill;
            panel.AutoScroll = true;

            Label lblTitulo = CrearTituloPanel("REGISTRO DE EXPEDIENTE");
            lblTitulo.Dock = DockStyle.Top;
            lblTitulo.Height = 45;

            panel.Controls.Add(lblTitulo);

            // Contenedor de los campos.
            TableLayoutPanel campos = new TableLayoutPanel();
            campos.Dock = DockStyle.Top;
            campos.ColumnCount = 1;
            campos.RowCount = 12;
            campos.Padding = new Padding(5);
            campos.AutoSize = true;

            campos.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
            campos.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));

            campos.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
            campos.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));

            campos.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
            campos.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));

            campos.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
            campos.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));

            campos.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
            campos.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));

            campos.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
            campos.RowStyles.Add(new RowStyle(SizeType.Absolute, 80));

            // DNI.
            campos.Controls.Add(CrearEtiqueta("DNI"), 0, 0);
            txtDNI = CrearTextBox();
            campos.Controls.Add(txtDNI, 0, 1);

            // Nombres.
            campos.Controls.Add(CrearEtiqueta("Nombres"), 0, 2);
            txtNombres = CrearTextBox();
            campos.Controls.Add(txtNombres, 0, 3);

            // Apellidos.
            campos.Controls.Add(CrearEtiqueta("Apellidos"), 0, 4);
            txtApellidos = CrearTextBox();
            campos.Controls.Add(txtApellidos, 0, 5);

            // Correo.
            campos.Controls.Add(CrearEtiqueta("Correo electrónico"), 0, 6);
            txtCorreo = CrearTextBox();
            campos.Controls.Add(txtCorreo, 0, 7);

            // Celular.
            campos.Controls.Add(CrearEtiqueta("Celular"), 0, 8);
            txtCelular = CrearTextBox();
            campos.Controls.Add(txtCelular, 0, 9);

            // Asunto.
            campos.Controls.Add(CrearEtiqueta("Asunto"), 0, 10);
            txtAsunto = CrearTextBox();
            txtAsunto.Multiline = true;
            txtAsunto.Height = 70;
            campos.Controls.Add(txtAsunto, 0, 11);

            panel.Controls.Add(campos);

            // Botón registrar.
            // Botón registrar.
            btnRegistrar = CrearBoton(
                "REGISTRAR EXPEDIENTE",
                Color.FromArgb(39, 174, 96));

            btnRegistrar.Dock = DockStyle.Top;
            btnRegistrar.Height = 45;
            btnRegistrar.Margin = new Padding(5, 15, 5, 5);

            // Conecta el botón con el método de registro.
            btnRegistrar.Click += (sender, e) => RegistrarExpediente();

            // Botón limpiar.
            btnLimpiar = CrearBoton(
                "LIMPIAR CAMPOS",
                Color.FromArgb(127, 140, 141));

            btnLimpiar.Dock = DockStyle.Top;
            btnLimpiar.Height = 40;

            // Conecta el botón con el método para limpiar.
            btnLimpiar.Click += (sender, e) => LimpiarCampos();

            // Panel para los botones.
            Panel panelBotones = new Panel();
            panelBotones.Dock = DockStyle.Top;
            panelBotones.Height = 100;
            panelBotones.Padding = new Padding(5, 10, 5, 0);

            panelBotones.Controls.Add(btnLimpiar);
            panelBotones.Controls.Add(btnRegistrar);

            panel.Controls.Add(panelBotones);

            // Estado del sistema.
            lblEstado = new Label();
            lblEstado.Text = "Sistema listo para registrar expedientes.";
            lblEstado.Dock = DockStyle.Bottom;
            lblEstado.Height = 50;
            lblEstado.ForeColor = Color.FromArgb(31, 78, 121);
            lblEstado.TextAlign = ContentAlignment.MiddleLeft;

            panel.Controls.Add(lblEstado);

            return panel;
        }

        // Crea el panel de consulta y visualización.
        private Panel CrearPanelConsulta()
        {
            Panel panel = CrearPanelBase();
            panel.Dock = DockStyle.Fill;

            // Título.
            Label lblTitulo = CrearTituloPanel("EXPEDIENTES REGISTRADOS");
            lblTitulo.Dock = DockStyle.Top;
            lblTitulo.Height = 45;

            panel.Controls.Add(lblTitulo);

            // Panel de búsqueda.
            Panel panelBusqueda = new Panel();
            panelBusqueda.Dock = DockStyle.Top;
            panelBusqueda.Height = 90;
            panelBusqueda.Padding = new Padding(5);

            Label lblBuscar = CrearEtiqueta("Buscar por código de expediente");
            lblBuscar.Dock = DockStyle.None;
            lblBuscar.Location = new Point(5, 5);
            lblBuscar.Size = new Size(300, 25);

            txtBuscarCodigo = CrearTextBox();
            txtBuscarCodigo.Dock = DockStyle.None;
            txtBuscarCodigo.Location = new Point(5, 35);
            txtBuscarCodigo.Size = new Size(220, 30);

            btnBuscar = CrearBoton(
                "BUSCAR",
                Color.FromArgb(52, 152, 219));

            btnBuscar.Location = new Point(235, 32);
            btnBuscar.Size = new Size(110, 40);

            // Conecta el botón con el método de búsqueda.
            btnBuscar.Click += (sender, e) => BuscarExpediente();

            panelBusqueda.Controls.Add(lblBuscar);
            panelBusqueda.Controls.Add(txtBuscarCodigo);
            panelBusqueda.Controls.Add(btnBuscar);

            panel.Controls.Add(panelBusqueda);

            // Panel de operaciones.
            Panel panelOperaciones = new Panel();
            panelOperaciones.Dock = DockStyle.Top;
            panelOperaciones.Height = 60;
            panelOperaciones.Padding = new Padding(5);

            btnOrdenar = CrearBoton(
                "ORDENAR POR CÓDIGO",
                Color.FromArgb(142, 68, 173));

            btnOrdenar.Location = new Point(5, 5);
            btnOrdenar.Size = new Size(200, 40);

            // Conecta el botón con el método de ordenamiento.
            btnOrdenar.Click += (sender, e) => OrdenarExpedientes();

            btnPruebas = CrearBoton(
                "EJECUTAR PRUEBAS",
                Color.FromArgb(230, 126, 34));

            btnPruebas.Location = new Point(215, 5);
            btnPruebas.Size = new Size(180, 40);

            // Conecta el botón con la ejecución de pruebas.
            btnPruebas.Click += (sender, e) => EjecutarPruebasSistema();

            panelOperaciones.Controls.Add(btnOrdenar);
            panelOperaciones.Controls.Add(btnPruebas);

            panel.Controls.Add(panelOperaciones);

            // Tabla de expedientes.
            dgvExpedientes = new DataGridView();
            dgvExpedientes.Dock = DockStyle.Fill;
            dgvExpedientes.BackgroundColor = Color.White;
            dgvExpedientes.BorderStyle = BorderStyle.None;
            dgvExpedientes.AllowUserToAddRows = false;
            dgvExpedientes.AllowUserToDeleteRows = false;
            dgvExpedientes.ReadOnly = true;
            dgvExpedientes.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
            dgvExpedientes.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvExpedientes.MultiSelect = false;
            dgvExpedientes.RowHeadersVisible = false;

            dgvExpedientes.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(31, 78, 121);

            dgvExpedientes.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;

            dgvExpedientes.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 10, FontStyle.Bold);

            dgvExpedientes.EnableHeadersVisualStyles = false;

            dgvExpedientes.Columns.Add("Codigo", "Código");
            dgvExpedientes.Columns.Add("DNI", "DNI");
            dgvExpedientes.Columns.Add("Nombres", "Nombres");
            dgvExpedientes.Columns.Add("Apellidos", "Apellidos");
            dgvExpedientes.Columns.Add("Correo", "Correo");
            dgvExpedientes.Columns.Add("Celular", "Celular");
            dgvExpedientes.Columns.Add("Asunto", "Asunto");
            dgvExpedientes.Columns.Add("Fecha", "Fecha");

            // Agrega primero la tabla, que ocupará el espacio restante.
            panel.Controls.Add(dgvExpedientes);

            // Agrega después los controles que ocupan espacio superior.
            panel.Controls.Add(panelOperaciones);
            panel.Controls.Add(panelBusqueda);
            panel.Controls.Add(lblTitulo);

            return panel;
        }

        // Crea un panel con apariencia uniforme.
        private Panel CrearPanelBase()
        {
            Panel panel = new Panel();
            panel.BackColor = Color.White;
            panel.Padding = new Padding(15);
            panel.Margin = new Padding(10);

            return panel;
        }

        // Crea una etiqueta.
        private Label CrearEtiqueta(string texto)
        {
            Label etiqueta = new Label();
            etiqueta.Text = texto;
            etiqueta.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            etiqueta.ForeColor = Color.FromArgb(50, 60, 70);
            etiqueta.Dock = DockStyle.Fill;
            etiqueta.TextAlign = ContentAlignment.MiddleLeft;

            return etiqueta;
        }

        // Crea un cuadro de texto.
        private TextBox CrearTextBox()
        {
            TextBox cuadro = new TextBox();
            cuadro.Dock = DockStyle.Fill;
            cuadro.Font = new Font("Segoe UI", 10);
            cuadro.Margin = new Padding(3);
            cuadro.BorderStyle = BorderStyle.FixedSingle;

            return cuadro;
        }

        // Crea un título para los paneles.
        private Label CrearTituloPanel(string texto)
        {
            Label etiqueta = new Label();
            etiqueta.Text = texto;
            etiqueta.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            etiqueta.ForeColor = Color.FromArgb(31, 78, 121);
            etiqueta.TextAlign = ContentAlignment.MiddleLeft;

            return etiqueta;
        }

        // Crea un botón con color y estilo uniforme.
        private Button CrearBoton(string texto, Color color)
        {
            Button boton = new Button();
            boton.Text = texto;
            boton.BackColor = color;
            boton.ForeColor = Color.White;
            boton.FlatStyle = FlatStyle.Flat;
            boton.FlatAppearance.BorderSize = 0;
            boton.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            boton.Cursor = Cursors.Hand;

            return boton;
        }

        // Registra un nuevo expediente en el sistema.
        private void RegistrarExpediente()
        {
            string error = "";

            // Obtiene los datos ingresados en los campos.
            string dni = txtDNI.Text.Trim();
            string nombres = txtNombres.Text.Trim();
            string apellidos = txtApellidos.Text.Trim();
            string correo = txtCorreo.Text.Trim();
            string celular = txtCelular.Text.Trim();
            string asunto = txtAsunto.Text.Trim();

            // ----------------------------------------
            // VALIDACIÓN DEL DNI.
            // ----------------------------------------

            if (!Validaciones.ValidarDNI(dni, out error))
            {
                MessageBox.Show(
                    error,
                    "Validación del DNI",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtDNI.Focus();
                return;
            }

            // ----------------------------------------
            // VALIDACIÓN DE NOMBRES.
            // ----------------------------------------

            if (!Validaciones.ValidarNombre(nombres, out error))
            {
                MessageBox.Show(
                    error,
                    "Validación de nombres",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtNombres.Focus();
                return;
            }

            // ----------------------------------------
            // VALIDACIÓN DE APELLIDOS.
            // ----------------------------------------

            if (!Validaciones.ValidarNombre(apellidos, out error))
            {
                MessageBox.Show(
                    error,
                    "Validación de apellidos",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtApellidos.Focus();
                return;
            }

            // ----------------------------------------
            // VALIDACIÓN DEL CORREO.
            // ----------------------------------------

            if (!Validaciones.ValidarCorreo(correo, out error))
            {
                MessageBox.Show(
                    error,
                    "Validación del correo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtCorreo.Focus();
                return;
            }

            // ----------------------------------------
            // VALIDACIÓN DEL CELULAR.
            // ----------------------------------------

            if (!Validaciones.ValidarCelular(celular, out error))
            {
                MessageBox.Show(
                    error,
                    "Validación del celular",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtCelular.Focus();
                return;
            }

            // ----------------------------------------
            // VALIDACIÓN DEL ASUNTO.
            // ----------------------------------------

            if (!Validaciones.ValidarAsunto(asunto, out error))
            {
                MessageBox.Show(
                    error,
                    "Validación del asunto",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtAsunto.Focus();
                return;
            }

            // ----------------------------------------
            // VERIFICACIÓN DE CAPACIDAD.
            // ----------------------------------------

            if (cantidadExpedientes >= Almacenamiento.CapacidadMaxima)
            {
                MessageBox.Show(
                    "Se alcanzó la capacidad máxima de expedientes.",
                    "Capacidad alcanzada",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            // ----------------------------------------
            // VERIFICACIÓN DE DUPLICADOS.
            // ----------------------------------------

            bool duplicado = Algoritmos.ExisteDuplicado(
                expedientes,
                cantidadExpedientes,
                dni,
                asunto);

            if (duplicado == true)
            {
                MessageBox.Show(
                    "Ya existe un expediente con el mismo DNI y asunto.",
                    "Expediente duplicado",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            // ----------------------------------------
            // GENERACIÓN DEL CÓDIGO.
            // ----------------------------------------

            string codigo = Algoritmos.GenerarCodigo(
                expedientes,
                cantidadExpedientes);

            // ----------------------------------------
            // CREACIÓN DEL OBJETO EXPEDIENTE.
            // ----------------------------------------

            Expediente nuevoExpediente = new Expediente(
                codigo,
                dni,
                nombres,
                apellidos,
                correo,
                celular,
                asunto,
                DateTime.Now.ToString("dd/MM/yyyy"));

            // ----------------------------------------
            // ALMACENAMIENTO EN EL ARREGLO.
            // ----------------------------------------

            expedientes[cantidadExpedientes] = nuevoExpediente;

            cantidadExpedientes++;

            // ----------------------------------------
            // GUARDADO EN EL ARCHIVO.
            // ----------------------------------------

            bool guardado = Almacenamiento.GuardarExpedientes(
                expedientes,
                cantidadExpedientes,
                out error);

            // Verifica si el archivo se guardó correctamente.
            if (guardado == false)
            {
                // Revierte el registro en el arreglo.
                cantidadExpedientes--;

                expedientes[cantidadExpedientes] = null;

                MessageBox.Show(
                    error,
                    "Error de almacenamiento",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }

            // ----------------------------------------
            // ACTUALIZACIÓN DE LA INTERFAZ.
            // ----------------------------------------

            ActualizarTabla();

            lblEstado.Text = "Expediente registrado: " + codigo;

            MessageBox.Show(
                "Expediente registrado correctamente.\n\nCódigo: " + codigo,
                "Registro exitoso",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            // Limpia los campos después del registro.
            LimpiarCampos();
        }

        // Limpia todos los campos del formulario.
        private void LimpiarCampos()
        {
            txtDNI.Clear();
            txtNombres.Clear();
            txtApellidos.Clear();
            txtCorreo.Clear();
            txtCelular.Clear();
            txtAsunto.Clear();

            txtDNI.Focus();
        }

        // Ordena los expedientes por código.
        private void OrdenarExpedientes()
        {
            // Ejecuta el algoritmo de ordenamiento por inserción.
            Algoritmos.OrdenarPorCodigo(
                expedientes,
                cantidadExpedientes);

            // Actualiza la tabla con el nuevo orden.
            ActualizarTabla();

            // Informa al usuario.
            lblEstado.Text = "Expedientes ordenados por código.";

            MessageBox.Show(
                "Los expedientes se ordenaron correctamente.",
                "Ordenamiento exitoso",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        // Busca un expediente mediante su código.
        private void BuscarExpediente()
        {
            // Obtiene el código ingresado.
            string codigoBuscado = txtBuscarCodigo.Text.Trim();

            // Verifica que el campo no esté vacío.
            if (codigoBuscado == "")
            {
                MessageBox.Show(
                    "Ingrese el código del expediente que desea buscar.",
                    "Campo vacío",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtBuscarCodigo.Focus();
                return;
            }

            // Ordena el arreglo antes de realizar la búsqueda binaria.
            Algoritmos.OrdenarPorCodigo(
                expedientes,
                cantidadExpedientes);

            // Actualiza la tabla con el arreglo ordenado.
            ActualizarTabla();

            // Ejecuta la búsqueda binaria.
            int posicion = Algoritmos.BuscarBinaria(
                expedientes,
                cantidadExpedientes,
                codigoBuscado);

            // Verifica si el expediente fue encontrado.
            if (posicion == -1)
            {
                MessageBox.Show(
                    "No se encontró un expediente con el código ingresado.",
                    "Expediente no encontrado",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                lblEstado.Text = "Expediente no encontrado.";
                return;
            }

            // Selecciona la fila del expediente encontrado.
            dgvExpedientes.ClearSelection();

            dgvExpedientes.Rows[posicion].Selected = true;

            dgvExpedientes.CurrentCell =
                dgvExpedientes.Rows[posicion].Cells[0];

            // Informa al usuario.
            lblEstado.Text = "Expediente encontrado: " + codigoBuscado;

            MessageBox.Show(
                "Expediente encontrado correctamente.",
                "Búsqueda exitosa",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        // Ejecuta las pruebas del sistema y muestra sus resultados.
        private void EjecutarPruebasSistema()
        {
            // Ejecuta las pruebas programadas.
            string[] resultados = Pruebas.EjecutarPruebas();

            // Construye el mensaje que se mostrará.
            string mensaje = "";

            // Recorre los resultados de las pruebas.
            for (int i = 0; i < resultados.Length; i++)
            {
                mensaje = mensaje + resultados[i] + Environment.NewLine;
            }

            // Muestra todos los resultados.
            MessageBox.Show(
                mensaje,
                "Resultados de las pruebas",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            // Actualiza el estado del sistema.
            lblEstado.Text = "Pruebas del sistema ejecutadas.";
        }
    }
}