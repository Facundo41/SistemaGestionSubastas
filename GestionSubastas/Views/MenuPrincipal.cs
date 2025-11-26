using GestionSubastas.Controllers;
using GestionSubastas.Models.Entities;
using System;
using System.Linq;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Drawing; // Asegurar que las dependencias de formularios estén completas

namespace GestionSubastas.Views
{
    // Asegúrate de que este formulario hereda de Form
    public partial class MenuPrincipal : Form
    {
        // Los Controllers se inicializan aquí, como ya lo tenías
        public readonly PostorController postorController;
        public readonly SubastadorController subastadorController;
        public readonly ArticuloController articuloController;
        public readonly SubastaController subastaController;

        // Constructor
        public MenuPrincipal()
        {
            InitializeComponent();
            postorController = new PostorController();
            subastadorController = new SubastadorController();
            articuloController = new ArticuloController();
            subastaController = new SubastaController();
            this.Load += MenuPrincipal_Load; // Aseguramos el nombre del manejador de carga
        }

        private void MenuPrincipal_Load(object sender, EventArgs e)
        {
            // Inicialización al cargar el formulario si es necesaria
        }

        private void BtnPostorForm_Click(object sender, EventArgs e)
        {
            PostorForm postorForm = new PostorForm(this);
            postorForm.Show();
            this.Hide();
        }

        private void BtnSubastadorForm_Click(object sender, EventArgs e)
        {
            SubastadorForm subastadorForm = new SubastadorForm(this);
            subastadorForm.Show();
            this.Hide();
        }

        private void BtnArticuloForm_Click(object sender, EventArgs e)
        {
            ArticuloForm articuloForm = new ArticuloForm(this);
            articuloForm.Show();
            this.Hide();
        }

        private void BtnSubastaForm_Click(object sender, EventArgs e)
        {
            try
            {
                // 1. Simular la obtención del Subastador actual, usando el constructor corregido.
                var subastadorActual = new Subastador(
                    id: 1,
                    userName: "AliceSubastadora",
                    password: "PasswordSegura123",
                    rol: "Subastador"
                );

                // 2. Crear una instancia del formulario MenuSubastas
                // Asegúrate de que esta variable se llama 'subastasMenu' y está bien declarada.
                MenuSubastas subastasMenu = new MenuSubastas(subastadorActual);

                // 3. Mostrar el nuevo formulario y ocultar el menú principal
                // CORRECCIÓN CS0120: Usar la variable instanciada 'subastasMenu'
                subastasMenu.Show(); // Línea 70
                this.Hide();

                // 4. Volver a mostrar el menú principal cuando el formulario de subastas se cierre
                // CORRECCIÓN CS0120: Usar la variable instanciada 'subastasMenu'
                subastasMenu.FormClosed += (s, args) => this.Show(); // Línea 74
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show($"Error de datos del Subastador simulado: {ex.Message}", "Error de Inicialización", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al intentar abrir el Menú de Subastas: {ex.Message}", "Error General", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Métodos de click vacíos que pueden existir en el Designer
        private void LblTitulo_Click(object sender, EventArgs e) { /* ... */ }
        private void LblSeccion_Click(object sender, EventArgs e) { /* ... */ }
    }
}