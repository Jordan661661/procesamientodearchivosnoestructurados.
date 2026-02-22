using System.Windows.Forms;
using System.Drawing;

namespace procesamientodearchivosnoestructurados_
{
    partial class Form1
    {
        private Button btnSeleccionar;
        private Button btnAnalizar;
        private Button btnBuscar;
        private Button btnEstadisticas;
        private Button btnGuardar;
        private Button btnGuardarArchivo;
        private TextBox txtContenido;
        private TextBox txtBuscar;
        private DataGridView dgvFrecuencias;
        private Label lblLineas;
        private Label lblPalabras;
        private Label lblCoincidencias;
        private Label lblEstado;

        /// <summary>
        /// Método requerido para el diseñador — inicializa controles.
        /// </summary>
        private void InitializeComponent()
        {
            btnSeleccionar = new Button();
            btnAnalizar = new Button();
            btnBuscar = new Button();
            btnEstadisticas = new Button();
            btnGuardar = new Button();
            btnGuardarArchivo = new Button();
            txtContenido = new TextBox();
            txtBuscar = new TextBox();
            dgvFrecuencias = new DataGridView();
            lblLineas = new Label();
            lblPalabras = new Label();
            lblCoincidencias = new Label();
            lblEstado = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvFrecuencias).BeginInit();
            SuspendLayout();
            // 
            // btnSeleccionar
            // 
            btnSeleccionar.Location = new Point(20, 20);
            btnSeleccionar.Name = "btnSeleccionar";
            btnSeleccionar.Size = new Size(140, 30);
            btnSeleccionar.TabIndex = 0;
            btnSeleccionar.Text = "Seleccionar archivo";
            btnSeleccionar.Click += btnSeleccionar_Click;
            // 
            // btnAnalizar
            // 
            btnAnalizar.Location = new Point(170, 20);
            btnAnalizar.Name = "btnAnalizar";
            btnAnalizar.Size = new Size(120, 30);
            btnAnalizar.TabIndex = 1;
            btnAnalizar.Text = "Analizar";
            btnAnalizar.Click += btnAnalizar_Click;
            // 
            // btnBuscar
            // 
            btnBuscar.Location = new Point(721, 17);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(120, 30);
            btnBuscar.TabIndex = 2;
            btnBuscar.Text = "Buscar palabra";
            btnBuscar.Click += btnBuscar_Click;
            // 
            // btnEstadisticas
            // 
            btnEstadisticas.Location = new Point(300, 20);
            btnEstadisticas.Name = "btnEstadisticas";
            btnEstadisticas.Size = new Size(140, 30);
            btnEstadisticas.TabIndex = 3;
            btnEstadisticas.Text = "Mostrar estadísticas";
            btnEstadisticas.Click += btnEstadisticas_Click;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(450, 20);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(120, 30);
            btnGuardar.TabIndex = 4;
            btnGuardar.Text = "Guardar resultados";
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnGuardarArchivo
            // 
            btnGuardarArchivo.Location = new Point(576, 20);
            btnGuardarArchivo.Name = "btnGuardarArchivo";
            btnGuardarArchivo.Size = new Size(139, 30);
            btnGuardarArchivo.TabIndex = 5;
            btnGuardarArchivo.Text = "Guardar archivo";
            btnGuardarArchivo.Click += btnGuardarArchivo_Click;
            // 
            // txtContenido
            // 
            txtContenido.AcceptsReturn = true;
            txtContenido.AcceptsTab = true;
            txtContenido.Location = new Point(20, 60);
            txtContenido.Multiline = true;
            txtContenido.Name = "txtContenido";
            txtContenido.ScrollBars = ScrollBars.Both;
            txtContenido.Size = new Size(760, 500);
            txtContenido.TabIndex = 6;
            // 
            // txtBuscar
            // 
            txtBuscar.Location = new Point(847, 19);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.Size = new Size(152, 27);
            txtBuscar.TabIndex = 6;
            // 
            // dgvFrecuencias
            // 
            dgvFrecuencias.AllowUserToAddRows = false;
            dgvFrecuencias.AllowUserToDeleteRows = false;
            dgvFrecuencias.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvFrecuencias.ColumnHeadersHeight = 29;
            dgvFrecuencias.Location = new Point(800, 60);
            dgvFrecuencias.Name = "dgvFrecuencias";
            dgvFrecuencias.ReadOnly = true;
            dgvFrecuencias.RowHeadersWidth = 51;
            dgvFrecuencias.Size = new Size(314, 500);
            dgvFrecuencias.TabIndex = 7;
            // 
            // lblLineas
            // 
            lblLineas.Location = new Point(20, 570);
            lblLineas.Name = "lblLineas";
            lblLineas.Size = new Size(200, 20);
            lblLineas.TabIndex = 8;
            lblLineas.Text = "Líneas: 0";
            // 
            // lblPalabras
            // 
            lblPalabras.Location = new Point(230, 570);
            lblPalabras.Name = "lblPalabras";
            lblPalabras.Size = new Size(200, 20);
            lblPalabras.TabIndex = 9;
            lblPalabras.Text = "Palabras: 0";
            // 
            // lblCoincidencias
            // 
            lblCoincidencias.Location = new Point(440, 570);
            lblCoincidencias.Name = "lblCoincidencias";
            lblCoincidencias.Size = new Size(300, 20);
            lblCoincidencias.TabIndex = 10;
            lblCoincidencias.Text = "Ocurrencias: 0";
            // 
            // lblEstado
            // 
            lblEstado.Location = new Point(20, 600);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(960, 40);
            lblEstado.TabIndex = 11;
            lblEstado.Text = "Estado: listo.";
            // 
            // Form1
            // 
            ClientSize = new Size(1281, 700);
            Controls.Add(btnSeleccionar);
            Controls.Add(btnAnalizar);
            Controls.Add(btnBuscar);
            Controls.Add(btnEstadisticas);
            Controls.Add(btnGuardar);
            Controls.Add(btnGuardarArchivo);
            Controls.Add(txtContenido);
            Controls.Add(txtBuscar);
            Controls.Add(dgvFrecuencias);
            Controls.Add(lblLineas);
            Controls.Add(lblPalabras);
            Controls.Add(lblCoincidencias);
            Controls.Add(lblEstado);
            Name = "Form1";
            Text = "Procesamiento de Archivos No Estructurados";
            ((System.ComponentModel.ISupportInitialize)dgvFrecuencias).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
