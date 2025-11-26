using GestionSubastas.Repositories;
using GestionSubastas.Models.Entities;
using System;
using System.Collections.Generic;

namespace GestionSubastas.Services
{
    public class ArticuloService
    {
        private ArticuloRepository _articuloRepository;

        public ArticuloService()
        {
            _articuloRepository = new ArticuloRepository();
        }

        public bool CrearArticulo(Articulo objetoArticulo)
        {
            _articuloRepository.AgregarArticulo(objetoArticulo);
            return true;
        }

        public Articulo ObtenerArticuloPorId(int id)
        {
            return _articuloRepository.ObtenerArticuloPorId(id);
        }

        public Articulo ObtenerArticuloPorNombre(string nombre)
        {
            return _articuloRepository.ObtenerArticuloPorNombre(nombre);
        }

        public List<Articulo> ObtenerTodosArticulos()
        {
            return _articuloRepository.ObtenerTodosArticulos();
        }

        public bool ExisteArticulo(int idArticulo)
        {
            return _articuloRepository.ExisteArticulo(idArticulo);
        }

        public bool ActualizarArticulo(Articulo objetoArticulo)
        {
            /*if (!ExisteArticulo(objetoArticulo.Id))
            {
                return false;
            }
            _articuloRepository.ActualizarArticulo(objetoArticulo);
            return true;*/

            try
            {
                _articuloRepository.ActualizarArticulo(objetoArticulo);
                return true;
            }
            catch (KeyNotFoundException)
            {
                return false;
            }
        }

        public bool EliminarArticulo(int idArticulo)
        {
            if (!ExisteArticulo(idArticulo))
            {
                return false;
            }
            _articuloRepository.EliminarArticulo(idArticulo);
            return true;
        }
    }
}
