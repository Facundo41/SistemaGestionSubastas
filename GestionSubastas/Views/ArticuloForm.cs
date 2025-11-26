using GestionSubastas.Controllers;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GestionSubastas.Views
{
    // Asumiendo la existencia de una clase Articulo en tu capa de modelos.
    // Ejemplo: public class Articulo { public int Id { get; set; } public string Nombre { get; set; } public decimal PrecioBase { get; set; } }

    public partial class ArticuloForm : Form
    {
        private Form _menuPrincipal;
        private ArticuloController _articuloController;

        // Bandera para prevenir la recursión infinita durante la actualización del ComboBox
        private bool _estaActualizandoCboArticulos = false;

        // Identificador del artículo seleccionado en el ComboBox.
        private int _articuloIdSeleccionado = -1;

        // Asumiendo la existencia de estos controles en el diseñador:
        // TxtNombreArticulo, TxtPrecioBase
        // BtnCrear, BtnActualizar, BtnEliminar, BtnVolverAInicio
        // CboArticulos (ComboBox)
        // LblRegistroExitoso, LblActualizacionExitosa, LblEliminacionExitosa (Nuevo)
        // LblErrorNombreArticulo, LblErrorPrecioBase
        // TimerOcultarEstado

        public ArticuloForm(MenuPrincipal menuPrincipal)
        {
            InitializeComponent();
            _menuPrincipal = menuPrincipal;
            _articuloController = menuPrincipal.articuloController;

            this.FormClosed += new FormClosedEventHandler(ArticuloForm_FormClosed);

            // Inicialización de la UI
            InicializarEstadoMensajes();
            ActualizarCboArticulos(); // Cargar la lista al iniciar
            ConfigurarFormularioInicial();
        }

        private void ArticuloForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (_menuPrincipal != null && !e.CloseReason.Equals(CloseReason.ApplicationExitCall))
            {
                _menuPrincipal.Show();
            }
        }

        private void InicializarEstadoMensajes()
        {
            // Oculta todos los mensajes de estado y error
            LblErrorNombreArticulo.Visible = false;
            LblErrorPrecioBase.Visible = false;
            LblRegistroExitoso.Visible = false;
            LblActualizacionExitosa.Visible = false;
            // Asegúrate de tener este Label en tu diseñador si quieres mensaje de eliminación
            // LblEliminacionExitosa.Visible = false; 
        }

        private void LimpiarCampos()
        {
            TxtNombreArticulo.Clear();
            TxtPrecioBase.Clear();
            _articuloIdSeleccionado = -1; // Resetear el ID seleccionado
            CboArticulos.SelectedIndex = -1;
            CboArticulos.Text = string.Empty;
        }

        private void ConfigurarFormularioInicial()
        {
            // Inicialmente, solo se permite Crear.
            BtnCrear.Enabled = true;
            BtnActualizar.Enabled = false;
            BtnEliminar.Enabled = false;
        }

        // --- Validación ---

        private bool ValidarEntradas(out string nombre, out decimal precioBase)
        {
            nombre = TxtNombreArticulo.Text.Trim();
            precioBase = 0;
            bool esValido = true;
            InicializarEstadoMensajes();

            // 1. VALIDACIÓN DEL NOMBRE
            if (string.IsNullOrWhiteSpace(nombre))
            {
                LblErrorNombreArticulo.Text = "El nombre es obligatorio.";
                LblErrorNombreArticulo.Visible = true;
                esValido = false;
            }

            // 2. VALIDACIÓN DEL PRECIO BASE
            if (string.IsNullOrWhiteSpace(TxtPrecioBase.Text))
            {
                LblErrorPrecioBase.Text = "Debe ingresar un precio base.";
                LblErrorPrecioBase.Visible = true;
                esValido = false;
            }
            else if (!decimal.TryParse(TxtPrecioBase.Text, out precioBase) || precioBase <= 0)
            {
                LblErrorPrecioBase.Text = "El precio debe ser un número válido mayor a cero.";
                LblErrorPrecioBase.Visible = true;
                esValido = false;
            }

            return esValido;
        }

        // --- Lógica del ComboBox (Búsqueda y Filtrado) ---

        private void ActualizarCboArticulos()
        {
            // 1. Activar la bandera ANTES de tocar el ComboBox
            _estaActualizandoCboArticulos = true;

            try
            {
                LimpiarCampos(); // Limpia los campos de texto

                // Llama a FiltrarCboArticulos con un filtro vacío para traer toda la lista.
                FiltrarCboArticulos(string.Empty);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al actualizar la lista de artículos: {ex.Message}");
            }
            finally
            {
                // 2. Desactivar la bandera SÍ o SÍ al finalizar el proceso
                _estaActualizandoCboArticulos = false;
            }
        }

        private void FiltrarCboArticulos(string filtro)
        {
            if (_estaActualizandoCboArticulos)
            {
                return;
            }

            List<object> articulosFiltrados = new List<object>();
            CboArticulos.BeginUpdate();

            try
            {
                // Asumiendo que _articuloController tiene un método ObtenerTodosArticulos()
                // y que el objeto Artículo tiene una propiedad 'Nombre'.
                var todosLosArticulos = _articuloController.ObtenerTodosArticulos();

                articulosFiltrados = todosLosArticulos
                    // Filtra por el nombre del artículo (sin distinguir mayúsculas/minúsculas)
                    .Where(a => a.NombreArticulo.IndexOf(filtro, StringComparison.OrdinalIgnoreCase) >= 0)
                    .ToList<object>();

                CboArticulos.DataSource = null;
                CboArticulos.DataSource = articulosFiltrados;

                // CRUCIAL: Reestablecer las propiedades de visualización
                // ASUMIMOS QUE TUS PROPIEDADES SON: "Nombre" y "Id"
                CboArticulos.DisplayMember = "Nombre";
                CboArticulos.ValueMember = "Id";

                CboArticulos.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar artículos filtrados: {ex.Message}", "Error de Carga", MessageBoxButtons.OK, MessageBoxIcon.Error);
                CboArticulos.DataSource = new List<object>();
            }
            finally
            {
                CboArticulos.EndUpdate();
            }
        }

        // --- Eventos de Botones y ComboBox ---

        private void CboArticulos_TextChanged(object sender, EventArgs e)
        {
            if (_estaActualizandoCboArticulos) return;

            // Si el texto cambia (el usuario escribe), se filtra la lista.
            string textoEscrito = CboArticulos.Text;
            int posicionCursor = CboArticulos.SelectionStart;

            // Al escribir, se deshabilita la edición/eliminación y se activa la creación
            BtnCrear.Enabled = true;
            BtnActualizar.Enabled = false;
            BtnEliminar.Enabled = false;

            // 3. Filtrar la lista usando el texto guardado
            FiltrarCboArticulos(textoEscrito);

            // 4. Restaurar el texto y el cursor
            CboArticulos.Text = textoEscrito;
            CboArticulos.SelectionStart = posicionCursor;
            CboArticulos.SelectionLength = 0;
        }

        private void CboArticulos_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Solo actuar si realmente hay un artículo seleccionado y no estamos actualizando la lista programáticamente
            if (_estaActualizandoCboArticulos || CboArticulos.SelectedIndex == -1)
            {
                ConfigurarFormularioInicial(); // Modo Crear
                LimpiarCampos();
                return;
            }

            // Cargar los datos del artículo seleccionado
            try
            {
                // El .SelectedValue debería devolver el ID (int)
                if (CboArticulos.SelectedValue is int idSeleccionado)
                {
                    _articuloIdSeleccionado = idSeleccionado;

                    // Llama al Controller para obtener el objeto completo
                    // Asumiendo un método ObtenerArticuloPorId(int id)
                    var articulo = _articuloController.ObtenerArticuloPorId(_articuloIdSeleccionado);

                    if (articulo != null)
                    {
                        // Rellenar los campos de texto
                        TxtNombreArticulo.Text = articulo.NombreArticulo;
                        TxtPrecioBase.Text = articulo.PrecioBase.ToString();

                        // Habilitar la edición y eliminación
                        BtnCrear.Enabled = false;
                        BtnActualizar.Enabled = true;
                        BtnEliminar.Enabled = true;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar datos del artículo: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                LimpiarCampos();
                ConfigurarFormularioInicial();
            }
        }

        private void BtnCrear_Click(object sender, EventArgs e)
        {
            if (!ValidarEntradas(out string nombre, out decimal precioBase))
            {
                return;
            }

            try
            {
                _articuloController.CrearArticulo(nombre, precioBase);

                LblRegistroExitoso.Text = "Artículo registrado correctamente.";
                LblRegistroExitoso.Visible = true;
                TimerOcultarEstado.Enabled = true;

                ActualizarCboArticulos(); 
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Error al crear artículo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ocurrió un error inesperado: {ex.Message}", "Error del Sistema", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnActualizar_Click(object sender, EventArgs e)
        {
            if (_articuloIdSeleccionado < 0)
            {
                MessageBox.Show("Debe seleccionar un artículo para actualizar.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidarEntradas(out string nombre, out decimal precioBase))
            {
                return;
            }

            try
            {
                _articuloController.ActualizarArticulo(_articuloIdSeleccionado, nombre);

                LblActualizacionExitosa.Text = "¡Artículo actualizado con éxito!";
                LblActualizacionExitosa.Visible = true;
                TimerOcultarEstado.Enabled = true;

                ActualizarCboArticulos(); // Recargar la lista y limpiar campos
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Error al actualizar artículo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ocurrió un error inesperado: {ex.Message}", "Error del Sistema", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            if (_articuloIdSeleccionado < 0)
            {
                MessageBox.Show("Debe seleccionar un artículo para eliminar.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult resultado = MessageBox.Show(
                $"¿Está seguro de que desea eliminar el artículo '{TxtNombreArticulo.Text}'?",
                "Confirmar Eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (resultado == DialogResult.Yes)
            {
                try
                {
                    // Asumiendo un método EliminarArticulo(int id) en el Controller
                    _articuloController.EliminarArticulo(_articuloIdSeleccionado);

                    // LblEliminacionExitosa.Text = "Artículo eliminado con éxito.";
                    // LblEliminacionExitosa.Visible = true; // Descomentar si tienes este Label
                    // TimerOcultarEstado.Enabled = true;

                    ActualizarCboArticulos();
                    MessageBox.Show("Artículo eliminado con éxito.", "Eliminación Completa", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (InvalidOperationException ex)
                {
                    MessageBox.Show(ex.Message, "Error al eliminar artículo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ocurrió un error inesperado: {ex.Message}", "Error del Sistema", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void TimerOcultarEstado_Tick(object sender, EventArgs e)
        {
            InicializarEstadoMensajes();
            TimerOcultarEstado.Enabled = false;
        }

        private void BtnVolverAInicio_Click(object sender, EventArgs e)
        {
            this.Hide();
            _menuPrincipal.Show();
            this.Close();
        }

        // --- Métodos de eventos de UI ---

        private void LblTitulo_Click(object sender, EventArgs e)
        {
            // Sin lógica
        }

        private void LblTitulo2_Click(object sender, EventArgs e)
        {
            // Sin lógica
        }

        private void TxtNombreArticulo_TextChanged(object sender, EventArgs e)
        {
            if (LblErrorNombreArticulo.Visible)
            {
                LblErrorNombreArticulo.Visible = false;
            }
        }

        private void TxtPrecioBase_TextChanged(object sender, EventArgs e)
        {
            if (LblErrorPrecioBase.Visible)
            {
                LblErrorPrecioBase.Visible = false;
            }
        }

        private void LblErrorNombreArticulo_Click(object sender, EventArgs e)
        {

        }

        private void LblErrorPrecioBase_Click(object sender, EventArgs e)
        {

        }

        private void LblRegistroExitoso_Click(object sender, EventArgs e)
        {

        }

        private void LblActualizacionExitosa_Click(object sender, EventArgs e)
        {

        }
    }
}