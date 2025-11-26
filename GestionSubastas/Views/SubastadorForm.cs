using System;
using System.Collections.Generic;
using System.ComponentModel;
using GestionSubastas.Controllers;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GestionSubastas.Views
{
    public partial class SubastadorForm : Form
    {
        private Form _menuPrincipal;
        private SubastadorController _subastadorController;

        public SubastadorForm(MenuPrincipal menuPrincipal)
        {
            InitializeComponent();
            _menuPrincipal = menuPrincipal;
            _subastadorController = menuPrincipal.subastadorController;

            this.FormClosed += new FormClosedEventHandler(SubastadorForm_FormClosed);

            ActualizarCboSubastadores();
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

        private void SubastadorForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            _menuPrincipal.Show();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void ActualizarCboSubastadores()
        {
            try
            {
                var subastadores = _subastadorController.ObtenerTodosSubastadores();

                CboSubastadores.DataSource = null;

                CboSubastadores.DataSource = subastadores.Select(s => new { Display = $"ID {s.Id}: {s.UserName}", Value = s.Id }).ToList();

                CboSubastadores.DisplayMember = "Display"; 
                CboSubastadores.ValueMember = "Value";    
                CboSubastadores.SelectedIndex = -1; 
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar subastadores: {ex.Message}", "Error de Carga", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValidarSeleccionSubastador()
        {
            if (CboSubastadores.SelectedIndex == -1 || CboSubastadores.SelectedValue == null)
            {
                MessageBox.Show("Debe seleccionar un subastador para editar o eliminar.", "Error de Selección",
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


        private void SubastadorForm_Load(object sender, EventArgs e)
        {
            ActualizarCboSubastadores();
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

        private void TxtPassword_TextChanged(object sender, EventArgs e)
        {
            if (LblErrorPassword.Visible)
            {
                LblErrorPassword.Visible = false;
            }
        }

        private void CboSubastadores_SelectedIndexChanged(object sender, EventArgs e)
        {
            TxtUserName.Clear();
            TxtPassword.Clear();
            InicializarEstadoMensajes();

            if (CboSubastadores.SelectedValue != null && CboSubastadores.SelectedValue is int idSubastador)
            {
                BtnCrear.Enabled = false;
                BtnActualizar.Enabled = true;
                try
                {
                    var subastadorSeleccionado = _subastadorController.ObtenerSubastadorPorId(idSubastador);

                    if (subastadorSeleccionado != null)
                    {
                        TxtUserName.Text = subastadorSeleccionado.UserName;
                        TxtPassword.Text = subastadorSeleccionado.Password;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al cargar datos del subastador: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                BtnCrear.Enabled = true;
                BtnActualizar.Enabled = false;
            }
        }

        private void BtnCrear_Click(object sender, EventArgs e)
        {
            InicializarEstadoMensajes();

            bool hayErrorDeVista = false;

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
                return;
            }

            try
            {
                _subastadorController.CrearSubastador(TxtUserName.Text, TxtPassword.Text);

                LblRegistroExitoso.Text = "Subastador registrado correctamente";
                LblRegistroExitoso.Visible = true;
                TimerOcultarEstado.Enabled = true; 

                TxtUserName.Clear();
                TxtPassword.Clear();
                ActualizarCboSubastadores();
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Error de Negocio: Registro fallido",
                                             MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ocurrió un error inesperado: {ex.Message}",
                                             "Error del Sistema", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnActualizar_Click(object sender, EventArgs e)
        {
            InicializarEstadoMensajes();

            if (!ValidarSeleccionSubastador())
            {
                return;
            }

            int idSubastador = (int)CboSubastadores.SelectedValue;
            string nuevoUserName = TxtUserName.Text.Trim();
            string nuevaPassword = TxtPassword.Text;

            try
            {
                _subastadorController.ActualizarSubastador(idSubastador, nuevoUserName, nuevaPassword);

                ManejarExitoActualizacion();

                ActualizarCboSubastadores();

                CboSubastadores.SelectedValue = idSubastador;
            }
            catch (ArgumentException ex) 
            {
                ManejarErrorDeValidacion(ex);
            }
            catch (InvalidOperationException ex) 
            {
                MessageBox.Show(ex.Message, "Error de Negocio: Actualización fallida",
                                             MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ocurrió un error inesperado al actualizar: {ex.Message}",
                                             "Error del Sistema", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            InicializarEstadoMensajes();

            if (!ValidarSeleccionSubastador())
            {
                return;
            }

            int idSubastador = (int)CboSubastadores.SelectedValue;

            DialogResult resultado = MessageBox.Show($"¿Está seguro de que desea eliminar al subastador ID {idSubastador}?",
                                                    "Confirmar Eliminación",
                                                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (resultado == DialogResult.Yes)
            {
                try
                {
                    _subastadorController.EliminarSubastador(idSubastador);
                    LblEliminadoOk.Text = $"Subastador ID {idSubastador} eliminado correctamente.";
                    LblEliminadoOk.Visible = true;
                    TimerOcultarEstado.Enabled = true; 
                    TxtUserName.Clear();
                    TxtPassword.Clear();
                    ActualizarCboSubastadores();
                }
                catch (KeyNotFoundException)
                {
                    MessageBox.Show("Error: El subastador seleccionado ya no existe en el sistema.", "Error del Sistema",
                                     MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ocurrió un error inesperado al eliminar: {ex.Message}",
                                     "Error del Sistema", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void TimerOcultarEstado_Tick(object sender, EventArgs e)
        {
            LblRegistroExitoso.Visible = false;
            LblActualizacionExitosa.Visible = false;
            LblEliminadoOk.Visible = false;
            TimerOcultarEstado.Enabled = false;
        }

        private void BtnVolverAInicio_Click(object sender, EventArgs e)
        {
            this.Hide();
            _menuPrincipal.Show();
            this.Close();
        }

        private void LblErrorUserName_Click(object sender, EventArgs e) { }
        private void LblErrorPassword_Click(object sender, EventArgs e) { }
        private void LblRegistroExitoso_Click(object sender, EventArgs e) { }
        private void LblActualizacionExitosa_Click(object sender, EventArgs e) { }
        private void LblEliminadoOk_Click(object sender, EventArgs e) { }
    }
}