using GestionSubastas.Controllers;
using GestionSubastas.Repositories;
using GestionSubastas.Services;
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
    public partial class PostorForm : Form
    {
        private Form _menuPrincipal;
        private PostorController _postorController;

        public PostorForm(MenuPrincipal menuPrincipal)
        {
            InitializeComponent();
            _menuPrincipal = menuPrincipal;
            _postorController = menuPrincipal.postorController;
            this.FormClosed += new FormClosedEventHandler(PostorForm_FormClosed);
            ActualizarCboPostores();
            InicializarEstadoMensajes();
        }

        private void InicializarEstadoMensajes()
        {
            LblErrorUserName.Visible = false;
            LblErrorPassword.Visible = false;
            LblRegistroExitoso.Visible = false;
            LblActualizacionExitosa.Visible = false;
            LblEliminadoOk.Visible = false;
        }

        private void PostorForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            _menuPrincipal.Show();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void LblTitulo1_Click(object sender, EventArgs e)
        {

        }

        private void LblTitulo2_Click(object sender, EventArgs e)
        {

        }

        private void TxtUserName_TextChanged(object sender, EventArgs e)
        {
            if (LblErrorUserName.Visible)
            {
                LblErrorUserName.Visible = false;
            }
        }

        private void LblErrorUserName_Click(object sender, EventArgs e)
        {

        }

        private void TxtPassword_TextChanged(object sender, EventArgs e)
        {
            if (LblErrorPassword.Visible)
            {
                LblErrorPassword.Visible = false;
            }
        }

        private void LblErrorPassword_Click(object sender, EventArgs e)
        {

        }

        private void CboPostores_SelectedIndexChanged(object sender, EventArgs e)
        {
            TxtUserName.Clear();
            TxtPassword.Clear();

            // Verifica que haya un valor seleccionado y que sea un ID (entero)
            if (CboPostores.SelectedValue != null && CboPostores.SelectedValue is int idPostor)
            {
                BtnCrear.Enabled = false;
                BtnActualizar.Enabled = true;
                try
                {
                    // 1. Llama al Controller para obtener el postor completo
                    var postorSeleccionado = _postorController.ObtenerPostorPorId(idPostor);

                    if (postorSeleccionado != null)
                    {
                        // 2. Carga los datos en los TextBox del panel de edición
                        TxtUserName.Text = postorSeleccionado.UserName;
                        TxtPassword.Text = postorSeleccionado.Password;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al cargar datos del postor: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                BtnCrear.Enabled = true;
                BtnActualizar.Enabled = false;
            }
        }

        private void ActualizarCboPostores()
        {
            try
            {
                // 1. Obtiene la lista de postores de la capa superior
                var postores = _postorController.ObtenerTodosPostores();

                CboPostores.DataSource = null;

                // 2. Proyecta los postores para mostrar ID y Nombre, mientras almacena el ID
                CboPostores.DataSource = postores.Select(p => new { Display = $"ID {p.Id}: {p.UserName}", Value = p.Id }).ToList();

                CboPostores.DisplayMember = "Display"; // Lo que el usuario ve
                CboPostores.ValueMember = "Value";     // Lo que se usa en la lógica (el ID)
                CboPostores.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar postores: {ex.Message}", "Error de Carga", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnCrear_Click(object sender, EventArgs e)
        {
            InicializarEstadoMensajes();

            bool hayErrorDeVista = false;

            // 1. VALIDACIÓN DE PRESENTACIÓN (CAMPOS VACÍOS)
            if (string.IsNullOrWhiteSpace(TxtUserName.Text))
            {
                LblErrorUserName.Text = "El nombre de usuario no puede estar vacío.";
                LblErrorUserName.Visible = true;
                hayErrorDeVista = true;
            }

            if (string.IsNullOrWhiteSpace(TxtPassword.Text))
            {
                LblErrorPassword.Text = "La contraseña no puede estar vacía.";
                LblErrorPassword.Visible = true;
                hayErrorDeVista = true;
            }

            if (hayErrorDeVista)
            {
                return; // Detiene la ejecución si hay errores de la Vista
            }

            // 2. OPERACIÓN DE NEGOCIO
            try
            {
                // Llamada al Controller
                _postorController.CrearPostor(TxtUserName.Text, TxtPassword.Text);

                // Éxito de REGISTRO (Usando Label temporal)
                LblRegistroExitoso.Text = "Postor registrado correctamente";
                LblRegistroExitoso.Visible = true;
                TimerOcultarEstado.Enabled = true; // Inicia el Timer

                // Limpieza y actualización
                TxtUserName.Clear();
                TxtPassword.Clear();
                ActualizarCboPostores();
            }
            catch (InvalidOperationException ex)
            {
                // CAPTURA DE ERRORES DE NEGOCIO (ej: nombre de usuario duplicado)
                MessageBox.Show(ex.Message, "Error de Negocio: Registro fallido",
                                             MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                // CAPTURA DE ERRORES DEL SISTEMA
                MessageBox.Show($"Ocurrió un error inesperado: {ex.Message}",
                                     "Error del Sistema", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LblRegistroExitoso_Click(object sender, EventArgs e)
        {

        }




        private bool ValidarSeleccionPostor()
        {
            if (CboPostores.SelectedIndex == -1 || CboPostores.SelectedValue == null)
            {
                MessageBox.Show("Debe seleccionar un postor para editar.", "Error de Selección",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private void ManejarExitoActualizacion()
        {
            LblActualizacionExitosa.Text = "¡Cambios realizados con éxito!";
            LblActualizacionExitosa.Visible = true;
            TimerOcultarEstado.Enabled = true;
        }

        private void ManejarErrorDeValidacion(ArgumentException ex)
        {
            // Usamos el ParamName o el mensaje para decidir qué Label de error mostrar,
            // asumiendo que el Modelo lanza ArgumentException para la validación de campos vacíos.
            string paramNameLower = ex.ParamName?.ToLower() ?? string.Empty;

            if (paramNameLower.Contains("username"))
            {
                LblErrorUserName.Text = ex.Message;
                LblErrorUserName.Visible = true;
            }
            else if (paramNameLower.Contains("password"))
            {
                LblErrorPassword.Text = ex.Message;
                LblErrorPassword.Visible = true;
            }
            else
            {
                MessageBox.Show(ex.Message, "Error de Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }




        private void BtnActualizar_Click(object sender, EventArgs e)
        {
            // 1. Resetear el estado visual (Delegación de UI)
            InicializarEstadoMensajes(); // Puedes reusar el método que ya tienes

            // 2. Validar selección (Delegación de UI)
            if (!ValidarSeleccionPostor())
            {
                return;
            }

            int idPostor = (int)CboPostores.SelectedValue;
            string nuevoUserName = TxtUserName.Text.Trim();
            string nuevaPassword = TxtPassword.Text;

            try
            {
                // 3. Llamada al Controller (Delegación de Lógica)
                _postorController.ActualizarPostor(idPostor, nuevoUserName, nuevaPassword);

                // 4. Manejo de éxito (Delegación de UI)
                ManejarExitoActualizacion();

                // 🔑 NOTA: MANTENEMOS la recarga manual OBLIGATORIAMENTE.
                // Como no podemos modificar las capas inferiores para usar INotifyPropertyChanged,
                // esta es la única forma de reflejar el cambio en la interfaz gráfica.
                ActualizarCboPostores();
            }
            catch (ArgumentException ex) // Captura validación (Modelo)
            {
                // 5. Manejo de error de validación (Delegación de UI)
                ManejarErrorDeValidacion(ex);
            }
            catch (InvalidOperationException ex) // Captura error de Negocio (Service)
            {
                MessageBox.Show(ex.Message, "Error de Negocio: Actualización fallida",
                                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex) // Captura error del Sistema
            {
                MessageBox.Show($"Ocurrió un error inesperado al actualizar: {ex.Message}",
                                                "Error del Sistema", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LblActualizacionExitosa_Click(object sender, EventArgs e)
        {

        }

        private void TimerOcultarEstado_Tick(object sender, EventArgs e)
        {
            LblRegistroExitoso.Visible = false;
            LblActualizacionExitosa.Visible = false;
            LblEliminadoOk.Visible = false;
            TimerOcultarEstado.Enabled = false;
        }

        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            // 0. Resetear visibilidad de los mensajes de éxito/error al empezar
            LblRegistroExitoso.Visible = false;
            LblActualizacionExitosa.Visible = false;
            LblEliminadoOk.Visible = false; // Asegura que el mensaje de eliminación esté oculto al inicio de la operación

            if (CboPostores.SelectedIndex == -1 || CboPostores.SelectedValue == null)
            {
                MessageBox.Show("Debe seleccionar un postor para eliminar.", "Error de Selección", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Obtener el ID del postor que se va a eliminar
            int idPostor = (int)CboPostores.SelectedValue;

            // 2. Pedir CONFIRMACIÓN (Mantenemos el MessageBox por ser una acción destructiva)
            DialogResult resultado = MessageBox.Show($"¿Está seguro de que desea eliminar al postor ID {idPostor}?",
                                                     "Confirmar Eliminación",
                                                     MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (resultado == DialogResult.Yes)
            {
                try
                {
                    // 3. Llamar al Controller para eliminar el postor
                    _postorController.EliminarPostor(idPostor);

                    // 4. MOSTRAR ÉXITO USANDO LblEliminadoOk
                    LblEliminadoOk.Text = $"Postor ID {idPostor} eliminado correctamente.";
                    LblEliminadoOk.Visible = true;
                    TimerOcultarEstado.Enabled = true; // Inicia el Timer

                    // Limpieza y actualización
                    TxtUserName.Clear();
                    TxtPassword.Clear();
                    ActualizarCboPostores();
                }
                catch (KeyNotFoundException)
                {
                    // Esto maneja el caso de que el postor ya haya sido eliminado por otra acción
                    MessageBox.Show("Error: El postor seleccionado ya no existe en el sistema.", "Error del Sistema",
                                     MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                catch (Exception ex)
                {
                    // CAPTURA DE ERRORES DEL SISTEMA
                    MessageBox.Show($"Ocurrió un error inesperado al eliminar: {ex.Message}",
                                     "Error del Sistema", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void LblEliminadoOk_Click(object sender, EventArgs e)
        {

        }

        private void PostorForm_Load(object sender, EventArgs e)
        {
            ActualizarCboPostores();
        }

        private void BtnVolverAInicio_Click(object sender, EventArgs e)
        {
            this.Hide();
            _menuPrincipal.Show();
            this.Close();
        }
    }
}
