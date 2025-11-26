using GestionSubastas.Controllers;
using GestionSubastas.Models.Entities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
// Asumimos que Articulo, Subasta, y Subastador son visibles gracias a los 'using'.

namespace GestionSubastas.Views
{
    public partial class MenuSubastas : Form
    {
        // 1. Uso del FQN (Fully Qualified Name) para evitar ambigüedad con el placeholder local Subastador (si existiera).
        private GestionSubastas.Models.Entities.Subastador _subastadorActual;
        private SubastaController _subastaController;
        private System.Windows.Forms.Timer _refreshTimer;

        // =========================================================
        // === CONSTRUCTOR CON SUBASATADOR REAL ===
        // =========================================================
        public MenuSubastas(GestionSubastas.Models.Entities.Subastador subastador)
        {
            InitializeComponent();

            this._subastadorActual = subastador;
            this._subastaController = new SubastaController();

            // Enlazar eventos de botones (ya definidos en Designer, pero se hace aquí por claridad)
            BtnAbrirSubasta.Click += BtnAbrirSubasta_Click;
            BtnCrearSubasta.Click += BtnCrearSubasta_Click;
            BtnRefrescar.Click += BtnRefrescar_Click;

            // Inicializar la vista y carga inicial de datos
            InicializarVista();
            CargarSubastas();
            ConfigurarTemporizador();
        }

        // =========================================================
        // === CONSTRUCTOR DEL DISEÑADOR (USA FQN) ===
        // =========================================================
        // 2. Uso del FQN para el Subastador por defecto del diseñador.
        public MenuSubastas() : this(new GestionSubastas.Models.Entities.Subastador
        {
            Id = 0,
            UserName = "Usuario Invitado",
            Rol = "Visitante",
            // Se asume que no necesitas más campos para este constructor
        })
        {
            // Este constructor llama al constructor principal con un Subastador por defecto.
        }

        // =========================================================
        // === MÉTODOS DE GESTIÓN Y CARGA
        // =========================================================

        private void InicializarVista()
        {
            this.Text = $"Menu Principal de Subastas - Usuario: {_subastadorActual.UserName}";

            // Configurar visibilidad del botón de creación basado en el Rol (Asumiendo que la entidad tiene la propiedad Rol)
            BtnCrearSubasta.Visible = (_subastadorActual.Rol == "Subastador");

            // Configuración del DataGridView
            DgvSubastas.AutoGenerateColumns = true;
            DgvSubastas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            DgvSubastas.ReadOnly = true;
        }

        /// <summary>
        /// Carga y actualiza el DataGridView con la lista de subastas activas.
        /// </summary>
        private void CargarSubastas()
        {
            try
            {
                // 1. Obtener datos del controlador
                // Asumimos que ObtenerTodasLasSubastasActivas devuelve List<Subasta>
                var subastas = _subastaController.ObtenerTodasSubastas();

                // 2. Mapear los datos para mostrarlos en el DataGridView (DGV)
                var data = subastas.Select(s => new
                {
                    Id = s.Id,
                    Articulo = s.Articulo != null ? s.Articulo.NombreArticulo : "N/A",
                    PrecioActual = s.MontoTotal.ToString("C"), // Formato moneda
                    PujaInicial = s.PujaInicial.ToString("C"), // Formato moneda
                    Subastador = s.Subastador != null ? s.Subastador.UserName : "N/A",
                    // Asumimos que la entidad Subasta tiene FechaYHoraInicial y Duracion
                    FechaFin = s.FechaYHoraInicial.Add(s.Duracion).ToString("dd/MM/yyyy HH:mm:ss"),
                    FinalizaEn = CalcularTiempoRestante(s.FechaYHoraInicial.Add(s.Duracion)),
                    ObjetoSubasta = s // El objeto completo (oculto en el DGV) para usarlo en el doble clic/botón
                }).ToList();

                // 3. Asignar al DataGridView
                DgvSubastas.DataSource = data;
                DgvSubastas.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar subastas: {ex.Message}", "Error de Carga", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Calcula el tiempo restante hasta la fecha de finalización.
        /// </summary>
        private string CalcularTiempoRestante(DateTime fechaFinalizacion)
        {
            TimeSpan restante = fechaFinalizacion - DateTime.Now;

            if (restante.TotalSeconds <= 0)
            {
                return "FINALIZADA";
            }

            // Formato d días, hh horas, mm minutos, ss segundos
            return restante.ToString(@"d\d\ hh\h\ mm\m\ ss\s");
        }

        /// <summary>
        /// Configura el temporizador para refrescar la lista cada segundo.
        /// </summary>
        private void ConfigurarTemporizador()
        {
            _refreshTimer = new System.Windows.Forms.Timer();
            _refreshTimer.Interval = 1000; // 1 segundo

            _refreshTimer.Tick += (sender, e) =>
            {
                // Esto solo actualiza las columnas de tiempo restante
                // Se podría optimizar para solo actualizar la columna 'FinalizaEn'
                if (this.Visible)
                {
                    CargarSubastas();
                }
            };

            _refreshTimer.Start();
        }

        // =========================================================
        // === MANEJADORES DE EVENTOS DEL USUARIO
        // =========================================================

        private void BtnRefrescar_Click(object sender, EventArgs e)
        {
            CargarSubastas();
            MessageBox.Show("Lista de subastas actualizada manualmente.", "Refrescar", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // Implementación del Botón Crear Subasta
        private void BtnCrearSubasta_Click(object sender, EventArgs e)
        {
            if (_subastadorActual.Rol != "Subastador")
            {
                MessageBox.Show("Solo los Subastadores pueden crear nuevas subastas.", "Permiso Denegado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Aquí debes usar la clase CrearSubastaForm real de tu proyecto
            // using (CrearSubastaForm crearForm = new CrearSubastaForm(_subastadorActual))
            // {
            //     DialogResult resultado = crearForm.ShowDialog();

            //     if (resultado == DialogResult.OK)
            //     {
            //         MessageBox.Show("¡Nueva subasta registrada con éxito! Actualizando la lista.", "Creación Exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //         CargarSubastas();
            //     }
            // }
            MessageBox.Show("Formulario de creación de subastas (CrearSubastaForm) no implementado en este ejemplo.", "Simulación", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnAbrirSubasta_Click(object sender, EventArgs e)
        {
            if (DgvSubastas.SelectedRows.Count == 0)
            {
                MessageBox.Show("Por favor, selecciona una subasta para ver su detalle.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Obtener el objeto Subasta completo desde la fila seleccionada
                var row = DgvSubastas.SelectedRows[0];
                var rowData = row.DataBoundItem as dynamic;
                Subasta subastaSeleccionada = rowData.ObjetoSubasta as Subasta;

                if (subastaSeleccionada != null)
                {
                    // Aquí debes usar la clase DetalleSubastaForm real de tu proyecto
                    // DetalleSubastaForm detalleForm = new DetalleSubastaForm(subastaSeleccionada, _subastadorActual);
                    // detalleForm.ShowDialog();

                    MessageBox.Show($"Abriendo detalles para la subasta ID {subastaSeleccionada.Id} del artículo: {subastaSeleccionada.Articulo.NombreArticulo}", "Detalle de Subasta", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CargarSubastas(); // Recargar por si el detalle hizo una puja
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al abrir la subasta: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // =========================================================
        // === Manejo del cierre del formulario (Limpieza) ===
        // =========================================================
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            // Detener y liberar el temporizador al cerrar
            if (_refreshTimer != null)
            {
                _refreshTimer.Stop();
                _refreshTimer.Dispose();
            }
            base.OnFormClosing(e);
        }

        // Dejo los métodos de evento vacíos ya que se asume que no tienen lógica crítica de UI
        private void CboPostorId_SelectedIndexChanged(object sender, EventArgs e) { /* Lógica de filtrado... */ }
        private void CboSubastadorId_SelectedIndexChanged(object sender, EventArgs e) { /* Lógica de filtrado... */ }
        private void DgvSubastas_CellContentClick(object sender, DataGridViewCellEventArgs e) { /* Lógica de clic de celda... */ }
    }
}