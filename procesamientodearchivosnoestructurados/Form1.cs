using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Forms;
using System.IO;

namespace procesamientodearchivosnoestructurados_
{
    public partial class Form1 : Form
    {
        private readonly AnalizadorTexto _analizador;
        private string _rutaArchivo; // ruta del archivo seleccionado
        private string _contenido;   // contenido leído

        public Form1()
        {
            InitializeComponent();
            _analizador = new AnalizadorTexto();

            // Asegurar que el TextBox permita edición y muestre el texto envuelto
            if (txtContenido != null)
            {
                txtContenido.ReadOnly = false;
                txtContenido.WordWrap = true;
                txtContenido.AcceptsReturn = true;
                txtContenido.AcceptsTab = true;
            }
        }

        // Evento: seleccionar archivo .txt
        private void btnSeleccionar_Click(object sender, EventArgs e)
        {
            try
            {
                using var ofd = new OpenFileDialog
                {
                    Filter = "Archivos de texto (*.txt)|*.txt|Todos los archivos (*.*)|*.*",
                    Title = "Seleccionar archivo .txt"
                };

                if (ofd.ShowDialog() != DialogResult.OK)
                    return;

                _rutaArchivo = ofd.FileName;

                // Validamos existencia del archivo antes de leer (requisito explicitado).
                if (!System.IO.File.Exists(_rutaArchivo))
                {
                    MessageBox.Show("El archivo no existe.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Leemos con la clase AnalizadorTexto
                _contenido = _analizador.LeerArchivo(_rutaArchivo);

                txtContenido.Text = _contenido;
                lblEstado.Text = $"Archivo cargado: {_rutaArchivo}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al seleccionar/leer el archivo: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Evento: analizar (calcular líneas, palabras y frecuencias)
        private void btnAnalizar_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(_contenido))
                {
                    MessageBox.Show("No hay contenido para analizar. Selecciona y carga un archivo primero.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Contadores
                int lineas = _analizador.ContarLineas(_contenido);
                int palabras = _analizador.ContarPalabras(_contenido);

                lblLineas.Text = $"Líneas: {lineas}";
                lblPalabras.Text = $"Palabras: {palabras}";

                // Frecuencia de palabras
                var frecuencias = _analizador.ObtenerFrecuenciaPalabras(_contenido);

                // Mostrar en DataGridView
                var lista = new List<FrecuenciaRow>();
                foreach (var kv in frecuencias)
                    lista.Add(new FrecuenciaRow { Palabra = kv.Key, Frecuencia = kv.Value });

                dgvFrecuencias.DataSource = lista;

                lblEstado.Text = "Análisis completado.";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error durante el análisis: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Evento: buscar palabra específica
        private void btnBuscar_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(_contenido))
                {
                    MessageBox.Show("Carga primero un archivo para buscar.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var palabra = txtBuscar.Text.Trim();
                if (string.IsNullOrWhiteSpace(palabra))
                {
                    MessageBox.Show("Introduce la palabra a buscar.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int ocurrencias = _analizador.BuscarPalabra(_contenido, palabra);
                lblCoincidencias.Text = $"Ocurrencias de \"{palabra}\": {ocurrencias}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al buscar la palabra: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Evento: mostrar estadísticas (muestra top N en el DataGridView si quieres)
        private void btnEstadisticas_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(_contenido))
                {
                    MessageBox.Show("Carga un archivo antes de mostrar estadísticas.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Ya se calcularon en btnAnalizar; aquí solo actualizamos una vista rápida
                int totalLineas = _analizador.ContarLineas(_contenido);
                int totalPalabras = _analizador.ContarPalabras(_contenido);
                var frecuencias = _analizador.ObtenerFrecuenciaPalabras(_contenido);

                var sb = new StringBuilder();
                sb.AppendLine($"Líneas totales: {totalLineas}");
                sb.AppendLine($"Palabras totales: {totalPalabras}");
                sb.AppendLine();
                sb.AppendLine("Top 20 palabras por frecuencia:");
                foreach (var kv in frecuencias)
                {
                    sb.AppendLine($"{kv.Key}: {kv.Value}");
                }

                // Mostrar en un cuadro de diálogo (o podría mostrarse en otro control)
                var statsForm = new Form
                {
                    Text = "Estadísticas",
                    Width = 600,
                    Height = 500
                };
                var txt = new TextBox { Multiline = true, ReadOnly = true, Dock = DockStyle.Fill, ScrollBars = ScrollBars.Both, Text = sb.ToString() };
                statsForm.Controls.Add(txt);
                statsForm.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al mostrar estadísticas: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Evento: guardar resultados en un nuevo archivo .txt
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(_contenido))
                {
                    MessageBox.Show("Carga y analiza un archivo antes de guardar resultados.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using var sfd = new SaveFileDialog
                {
                    Filter = "Archivos de texto (*.txt)|*.txt|Todos los archivos (*.*)|*.*",
                    Title = "Guardar resultados"
                };

                if (sfd.ShowDialog() != DialogResult.OK)
                    return;

                // Construimos el texto de resultados
                var sb = new StringBuilder();
                sb.AppendLine($"Archivo analizado: {_rutaArchivo}");
                sb.AppendLine($"Fecha: {DateTime.Now}");
                sb.AppendLine();
                sb.AppendLine(lblLineas.Text);
                sb.AppendLine(lblPalabras.Text);
                sb.AppendLine(lblCoincidencias.Text);
                sb.AppendLine();
                sb.AppendLine("Frecuencia de palabras:");
                foreach (var row in (IEnumerable<FrecuenciaRow>)dgvFrecuencias.DataSource ?? new List<FrecuenciaRow>())
                {
                    sb.AppendLine($"{row.Palabra}\t{row.Frecuencia}");
                }

                _analizador.GuardarResultados(sfd.FileName, sb.ToString());
                MessageBox.Show("Resultados guardados correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                lblEstado.Text = $"Resultados guardados: {sfd.FileName}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar resultados: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Guarda los cambios realizados en el TextBox de vuelta al archivo seleccionado
        private void btnGuardarArchivo_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(_rutaArchivo))
                {
                    MessageBox.Show("No hay archivo seleccionado. Selecciona uno primero.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var r = MessageBox.Show($"¿Deseas guardar los cambios en:\n{_rutaArchivo} ?", "Confirmar guardado", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (r != DialogResult.Yes) return;

                using var writer = new StreamWriter(_rutaArchivo, false, Encoding.UTF8);
                writer.Write(txtContenido.Text);

                _contenido = txtContenido.Text;
                lblEstado.Text = $"Archivo guardado: {_rutaArchivo}";
                MessageBox.Show("Archivo guardado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar el archivo: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Clase auxiliar para enlazar al DataGridView
        private class FrecuenciaRow
        {
            public string Palabra { get; set; }
            public int Frecuencia { get; set; }
        }
    }
}
