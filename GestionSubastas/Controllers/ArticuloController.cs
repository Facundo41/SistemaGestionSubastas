using GestionSubastas.Models.Entities;
using GestionSubastas.Services;
using GestionSubastas.Repositories;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Forms;
using GestionSubastas.Views;

namespace GestionSubastas.Controllers
{
    public class ArticuloController
    {
        private ArticuloService _articuloService;

        public ArticuloController()
        {
            _articuloService = new ArticuloService();
        }

        public bool CrearArticulo(string nombreArticulo, decimal precioBase)
        {
            Articulo nuevoArticulo = new Articulo(nombreArticulo, precioBase);
            return _articuloService.CrearArticulo(nuevoArticulo);
        }

        public List<Articulo> ObtenerTodosArticulos()
        {
            return _articuloService.ObtenerTodosArticulos();
        }

        public Articulo ObtenerArticuloPorId(int id)
        {
            return _articuloService.ObtenerArticuloPorId(id);
        }

        public Articulo ObtenerArticuloPorNombre(string nombre)
        {
            return _articuloService.ObtenerArticuloPorNombre(nombre);
        }

        public bool ActualizarArticulo(int idArticulo, string nuevoNombre)
        {

            Articulo articuloOriginal = _articuloService.ObtenerArticuloPorId(idArticulo);

            if (articuloOriginal == null)
            {
                return false;
            }
            articuloOriginal.NombreArticulo = nuevoNombre;
            return _articuloService.ActualizarArticulo(articuloOriginal);
        }

        public bool EliminarArticulo(int idArticulo)
        {
            return _articuloService.EliminarArticulo(idArticulo);
        }

        public bool ExisteArticulo(int idArticulo)
        {
            return _articuloService.ExisteArticulo(idArticulo);
        }
    }
}
