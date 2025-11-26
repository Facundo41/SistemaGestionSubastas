using GestionSubastas.Controllers;
using GestionSubastas.Models.Entities;
using GestionSubastas.Repositories;
using GestionSubastas.Services;
using GestionSubastas.Views;
using System;
using System.Text;
using System.Windows.Forms;

namespace GestionSubastas
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            SubastaController subastaController = new SubastaController();

            ProbarCapaSubasta();
            /*Application.Run(new MenuPrincipal());*/
        }

        private static void ProbarCapaSubasta()
        {
            try
            {
                PostorController postorController = new PostorController();
                SubastadorController subastadorController = new SubastadorController();
                ArticuloController articuloController = new ArticuloController();
                SubastaController subastaController = new SubastaController();

                MessageBox.Show("Iniciando prueba de la capa Subasta...", "Prueba Subasta", MessageBoxButtons.OK, MessageBoxIcon.Information);

                postorController.CrearPostor("Ana", "asd");
                postorController.CrearPostor("Beto", "asd");
                postorController.CrearPostor("Carlos", "asd");
                subastadorController.CrearSubastador("Pepe", "wer");
                articuloController.CrearArticulo("Cuadro Renacentista", 1000.00m);

                Postor? postorAna = postorController.ObtenerPostorPorUsuario("Ana");
                Postor? postorBeto = postorController.ObtenerPostorPorUsuario("Beto");
                Postor? postorCarlos = postorController.ObtenerPostorPorUsuario("Carlos");

                Subastador? subastadorPrincipal = subastadorController.ObtenerSubastadorPorUsuario("Pepe");

                Articulo? articuloPrincipal = articuloController.ObtenerArticuloPorNombre("Cuadro Renacentista");

                bool creada = subastaController.CrearSubasta(subastadorPrincipal, articuloPrincipal, 50.00m, TimeSpan.FromSeconds(15));

                if (!creada)
                {
                    throw new InvalidOperationException("Fallo al crear la subasta.");
                }

                Subasta subasta = subastaController.ObtenerTodasSubastas().Last(); 

                MessageBox.Show($"Subasta ID {subasta.Id} creada.\nMonto Inicial: {subasta.MontoTotal:C}\nHora Fin: {subasta.HoraFin:HH:mm:ss}","Subasta: Creación Exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information);

                subastaController.RealizarPuja(subasta.Id, postorAna.Id);
                MessageBox.Show($"Puja de {postorAna.UserName}. Monto: {subasta.MontoTotal:C} | Ganador: {subasta.PostorGanador?.UserName}", "Subasta: Puja 1", MessageBoxButtons.OK, MessageBoxIcon.Information);

                subastaController.RealizarPuja(subasta.Id, postorBeto.Id);
                MessageBox.Show($"Puja de {postorBeto.UserName}. Monto: {subasta.MontoTotal:C} | Ganador: {subasta.PostorGanador?.UserName}", "Subasta: Puja 2", MessageBoxButtons.OK, MessageBoxIcon.Information);

                subastaController.RealizarPuja(subasta.Id, postorCarlos.Id);
                MessageBox.Show($"Puja de {postorCarlos.UserName}. Monto: {subasta.MontoTotal:C} | Ganador: {subasta.PostorGanador?.UserName}", "Subasta: Puja 3", MessageBoxButtons.OK, MessageBoxIcon.Information);

                MessageBox.Show("La subasta finalizará en 10 segundos. Esperando...", "Subasta: Espera", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                

                Postor? ganador = subastaController.DeterminarGanador(subasta.Id);

                string resultadoGanador = "Nadie ganó";
                if (ganador != null)
                {
                    resultadoGanador = $"Ganador: {ganador.UserName}\nMonto Final: {subasta.MontoTotal:C}";
                }
                else
                {
                    resultadoGanador = "Nadie ganó (Puede que nadie pujara o la subasta no terminó correctamente).";
                }

                MessageBox.Show(resultadoGanador, "Subasta: Ganador Final", MessageBoxButtons.OK, MessageBoxIcon.Question);

                MessageBox.Show("Intentando pujar después de la hora de finalización...", "Subasta: Prueba Post-Final", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                try
                {
                    subastaController.RealizarPuja(subasta.Id, postorAna.Id);
                }
                catch (InvalidOperationException ex)
                {
                    MessageBox.Show($"Error esperado: {ex.Message}", "Subasta: Validación Exitosa", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                }

                MessageBox.Show("Prueba de Subasta Finalizada.", "Fin de Prueba", MessageBoxButtons.OK, MessageBoxIcon.Information);

                return;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error durante la prueba de Subasta: {ex.Message}\nStack: {ex.StackTrace}","Error de Prueba Crítico", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }






            /*
            try
            {
                PostorController postorController = new PostorController();

                MessageBox.Show("Iniciando prueba de la capa Postor...", "Prueba Postor", MessageBoxButtons.OK, MessageBoxIcon.Information);

                postorController.CrearPostor("Santiago", "clave123");
                postorController.CrearPostor("Juan", "clave123");
                postorController.CrearPostor("Pepe", "clave123");
                MessageBox.Show("3 postores creados correctamente.", "Postor: Creación Exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information);

                try
                {
                    postorController.CrearPostor("Santiago", "456jki");
                }
                catch (InvalidOperationException)
                {
                    MessageBox.Show($"Validación exitosa (Unicidad):\nEl Postor 'Santiago' no se pudo crear por duplicidad (UserName ya existe).", "Postor: Validación de Duplicación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

                var postoresEncontrados = postorController.ObtenerTodosPostores();
                StringBuilder listadoPostores = new StringBuilder();
                listadoPostores.AppendLine("Prueba de Capas de Postor");
                listadoPostores.AppendLine($"Postores registrados ({postoresEncontrados.Count}):\n");

                foreach (var postor in postoresEncontrados)
                {
                    listadoPostores.AppendLine($"ID {postor.Id}: {postor.UserName}");
                }

                int idAActualizar = postoresEncontrados[0].Id;
                string nuevoPassword = "Santiago_Fuerte";

                bool actualizado = postorController.ActualizarPostor(idAActualizar, "Santiago_Nuevo", nuevoPassword);

                if (actualizado)
                {
                    MessageBox.Show($"Postor ID {idAActualizar} (Santiago) actualizado correctamente.", "Postor: Actualización Exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                MessageBox.Show(listadoPostores.ToString(), "Postor: Listado Final", MessageBoxButtons.OK, MessageBoxIcon.Information);

                int idAEliminar = postoresEncontrados[2].Id;
                bool eliminado = postorController.EliminarPostor(idAEliminar);

                if (eliminado)
                {
                    MessageBox.Show($"Postor ID {idAEliminar} (Pepe) eliminado correctamente.", "Postor: Eliminación Exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                MessageBox.Show("Prueba de Postor Finalizada.", "Fin de Prueba", MessageBoxButtons.OK, MessageBoxIcon.Information);

                return;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error durante la prueba de Postor: {ex.Message}", "Error de Prueba", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }*/





            /*
            try
            {
                SubastadorController subastadorController = new SubastadorController();

                subastadorController.CrearSubastador("Maria", "pass1");
                subastadorController.CrearSubastador("Carlos", "pass2");
                MessageBox.Show("2 subastadores creados correctamente.", "Subastador: Creación Exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information);

                try
                {
                    subastadorController.CrearSubastador("Maria", "contraseñaNueva");
                }
                catch (InvalidOperationException)
                {
                    MessageBox.Show($"Validación exitosa (Unicidad):\nLa Subastadora 'Maria' no se pudo crear por duplicidad (UserName ya existe).",
                                    "Subastador: Validación de Duplicación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

                var subastadoresEncontrados = subastadorController.ObtenerTodosSubastadores();
                StringBuilder listadoSubastadores = new StringBuilder();
                listadoSubastadores.AppendLine("Prueba de Capas de Subastador");
                listadoSubastadores.AppendLine($"Subastadores registrados ({subastadoresEncontrados.Count}):\n");

                foreach (var subastador in subastadoresEncontrados)
                {
                    listadoSubastadores.AppendLine($"ID {subastador.Id}: {subastador.UserName}");
                }

                int idAActualizar = subastadoresEncontrados[0].Id;
                string nuevoPassword = "Maria_Fuerte";

                bool actualizado = subastadorController.ActualizarSubastador(idAActualizar, "Maria", nuevoPassword);

                if (actualizado)
                {
                    MessageBox.Show($"Subastador ID {idAActualizar} (Maria) actualizado correctamente.", "Subastador: Actualización Exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                MessageBox.Show(listadoSubastadores.ToString(), "Subastador: Listado Final", MessageBoxButtons.OK, MessageBoxIcon.Information);

                int idAEliminar = subastadoresEncontrados[1].Id;
                bool eliminado = subastadorController.EliminarSubastador(idAEliminar);

                if (eliminado)
                {
                    MessageBox.Show($"Subastador ID {idAEliminar} (Carlos) eliminado correctamente.", "Subastador: Eliminación Exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                MessageBox.Show("Prueba de Subastador Finalizada.", "Fin de Prueba", MessageBoxButtons.OK, MessageBoxIcon.Information);

                return;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error durante la prueba de Subastador: {ex.Message}", "Error de Prueba", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }*/







            /*
            try
            {
                ArticuloController articuloController = new ArticuloController();

                articuloController.CrearArticulo("PC de escritorio", 2500.00m);
                articuloController.CrearArticulo("Reloj Antiguo", 150.50m);
                MessageBox.Show("2 artículos creados correctamente.", "Articulo: Creación Exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information);

                try
                {
                    articuloController.CrearArticulo("Articulo Cero", 0.00m);
                }
                catch (ArgumentException ex)
                {
                    MessageBox.Show($"Validación exitosa (Precio Base):\n{ex.Message}","Articulo: Validación de Creación",MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

                List<Articulo> articulosEncontrados = articuloController.ObtenerTodosArticulos();
                StringBuilder listadoArticulos = new StringBuilder();
                listadoArticulos.AppendLine($"Artículos registrados ({articulosEncontrados.Count}):\n");

                foreach (var articulo in articulosEncontrados)
                {
                    listadoArticulos.AppendLine($"ID {articulo.Id}: {articulo.NombreArticulo} - Precio Base: {articulo.PrecioBase:C2}");
                }
                MessageBox.Show(listadoArticulos.ToString(), "Articulo: Listado Inicial", MessageBoxButtons.OK, MessageBoxIcon.Information);

                int idArticuloACambiar = articulosEncontrados[0].Id;
                string nuevoNombre = "PC de escritorio";

                bool actualizado = articuloController.ActualizarArticulo(idArticuloACambiar, nuevoNombre);

                if (actualizado)
                {
                    Articulo articuloRevisado = articuloController.ObtenerArticuloPorId(idArticuloACambiar);
                    MessageBox.Show(
                        $"Articulo ID {idArticuloACambiar} actualizado:\n" +
                        $"Nombre Antiguo: {articulosEncontrados[0].NombreArticulo}\n" +
                        $"Nombre Nuevo: {articuloRevisado.NombreArticulo}\n" +
                        $"Precio Base: {articuloRevisado.PrecioBase:C2}",
                        "Articulo: Actualización Exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                int idArticuloAEliminar = articulosEncontrados[1].Id;
                bool eliminado = articuloController.EliminarArticulo(idArticuloAEliminar);

                if (eliminado)
                {
                    MessageBox.Show($"Articulo ID {idArticuloAEliminar} eliminado correctamente.", "Articulo: Eliminación Exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show($"Fallo al intentar eliminar Articulo ID {idArticuloAEliminar}.", "Articulo: Fallo Eliminación", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

                MessageBox.Show("Prueba de Artículo Finalizada.", "Fin de Prueba", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error fatal durante la prueba de Artículo: {ex.Message}", "Error de Prueba", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }*/
        }
        

    }
}