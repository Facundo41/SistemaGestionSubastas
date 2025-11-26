using GestionSubastas.Models.Entities;
using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Linq;

namespace GestionSubastas.Views
{
    public partial class CrearSubastaForm : Form
    {
        private Subastador _subastadorActual;
        // Usaremos el controlador para simular la lógica de persistencia
        private SubastaController _subastaController = new SubastaController();

        // Constructor que recibe al subastador que está creando la subasta
        public CrearSubastaForm(Subastador subastador)
        {
            InitializeComponent();
            _subastadorActual = subastador;
        }

        // =========================================================
        // === CARGA DEL FORMULARIO
        // =========================================================

        private void CrearSubastaForm_Load(object sender, EventArgs e)
        {
            // 1. Establecer el valor mínimo del DateTimePicker (mínimo 1 hora en el futuro)
            DtpFechaFinalizacion.MinDate = DateTime.Now.AddHours(1);

            // 2. Establecer un valor inicial razonable (ejemplo: 24 horas en el futuro)
            DtpFechaFinalizacion.Value = DateTime.Now.AddDays(1);

            this.Text = $"Crear Subasta - Subastador: {_subastadorActual.UserName}";
        }

        // =========================================================
        // === MANEJADORES DE EVENTOS
        // =========================================================

        private void BtnCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void BtnCrear_Click(object sender, EventArgs e)
        {
            if (!ValidarEntradas())
            {
                return;
            }

            try
            {
                // 1. Recoger y Parsear Datos (Ya no incluye la descripción)
                string nombre = TxtArticuloNombre.Text.Trim();
                decimal precioBase = decimal.Parse(TxtPrecioBase.Text.Trim());
                DateTime fechaFinalizacion = DtpFechaFinalizacion.Value;

                // 2. Crear el objeto Articulo (Ya no se le asigna la descripción)
                var nuevoArticulo = new Articulo
                {
                    ArticuloId = _subastaController.GetNextArticuloId(),
                    Nombre = nombre
                    // Ya no se incluye Descripcion
                };

                // 3. Crear el objeto Subasta
                var nuevaSubasta = new Subasta
                {
                    Articulo = nuevoArticulo,
                    PrecioBase = precioBase,
                    FechaInicio = DateTime.Now,
                    FechaFinalizacion = fechaFinalizacion,
                    Subastador = _subastadorActual,
                    Ofertas = new List<Oferta>()
                };

                // 4. Guardar la subasta (simulado)
                _subastaController.CrearSubasta(nuevaSubasta);

                MessageBox.Show($"Subasta para '{nombre}' creada con éxito. Precio Base: {precioBase:C}", "Creación Exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // 5. Cerrar y devolver OK para refrescar el menú principal
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ocurrió un error al crear la subasta: {ex.Message}", "Error de Creación", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValidarEntradas()
        {
            // Validar Nombre
            if (string.IsNullOrWhiteSpace(TxtArticuloNombre.Text))
            {
                MessageBox.Show("El nombre del artículo no puede estar vacío.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                TxtArticuloNombre.Focus();
                return false;
            }

            // Validar Precio Base
            if (!decimal.TryParse(TxtPrecioBase.Text, out decimal precio) || precio <= 0)
            {
                MessageBox.Show("El Precio Base debe ser un número positivo válido.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                TxtPrecioBase.Focus();
                return false;
            }
            if (DtpFechaFinalizacion.Value <= DateTime.Now.AddHours(1))
            {
                MessageBox.Show("La fecha de finalización debe ser al menos una hora en el futuro.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }
        public class Subasta
        {
            public int SubastaId { get; set; }
            public Articulo Articulo { get; set; }
            public decimal PrecioBase { get; set; }
            public DateTime FechaInicio { get; set; }
            public DateTime FechaFinalizacion { get; set; }
            public Subastador Subastador { get; set; }
            public List<Oferta> Ofertas { get; set; } = new List<Oferta>();
        }

        public class Articulo
        {
            public int ArticuloId { get; set; }
            public string Nombre { get; set; }
        }

        public class Oferta
        {
            public int OfertaId { get; set; }
            public decimal Monto { get; set; }
        }
        public class SubastaController
        {
            private static List<Subasta> _subastas = new List<Subasta>();
            private static int _nextSubastaId = 1000;
            private static int _nextArticuloId = 2000;

            public SubastaController()
            {
                if (!_subastas.Any())
                {
                    InitializeData();
                }
            }

            private void InitializeData()
            {
                var subastador1 = new Subastador { Id = 1, UserName = "AliceSubastadora", Rol = "Subastador" };
                var subastador2 = new Subastador { Id = 2, UserName = "BobComprador", Rol = "Comprador" };

                _subastas.AddRange(new List<Subasta>
                {
                    new Subasta
                    {
                        SubastaId = _nextSubastaId++,
                        Articulo = new Articulo { ArticuloId = _nextArticuloId++, Nombre = "Reloj Antiguo de Bolsillo" },
                        PrecioBase = 150.00m,
                        FechaInicio = DateTime.Now.AddDays(-1),
                        FechaFinalizacion = DateTime.Now.AddMinutes(5),
                        Subastador = subastador1,
                        Ofertas = new List<Oferta> { new Oferta { Monto = 200.00m }, new Oferta { Monto = 210.00m } }
                    },
                    new Subasta
                    {
                        SubastaId = _nextSubastaId++,
                        Articulo = new Articulo { ArticuloId = _nextArticuloId++, Nombre = "Pintura Abstracta 'El Vacio'" },
                        PrecioBase = 500.00m,
                        FechaInicio = DateTime.Now.AddDays(-1),
                        FechaFinalizacion = DateTime.Now.AddHours(25),
                        Subastador = subastador2,
                        Ofertas = new List<Oferta> { new Oferta { Monto = 550.00m } }
                    },
                    new Subasta
                    {
                        SubastaId = _nextSubastaId++,
                        Articulo = new Articulo { ArticuloId = _nextArticuloId++, Nombre = "Lote de Monedas Raras" },
                        PrecioBase = 800.00m,
                        FechaInicio = DateTime.Now.AddDays(-1),
                        FechaFinalizacion = DateTime.Now.AddDays(7),
                        Subastador = subastador1,
                        Ofertas = new List<Oferta>()
                    }
                });
            }

            public int GetNextArticuloId() => _nextArticuloId;

            public void CrearSubasta(Subasta nuevaSubasta)
            {
                nuevaSubasta.SubastaId = _nextSubastaId++;
                _nextArticuloId++;
                _subastas.Add(nuevaSubasta);
            }

            public List<Subasta> ObtenerTodasLasSubastasActivas()
            {
                return _subastas.Where(s => s.FechaFinalizacion > DateTime.Now).ToList();
            }
        }

        private void DtpFechaFinalizacion_ValueChanged(object sender, EventArgs e)
        {

        }
    }
}