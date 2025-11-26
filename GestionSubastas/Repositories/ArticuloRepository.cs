using GestionSubastas.Models.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace GestionSubastas.Repositories
{
    public class ArticuloRepository
    {
        private static List<Articulo> _articulosRegistrados = new List<Articulo>();
        private static int _contadorID = 1;

        public ArticuloRepository()
        {

        }

        public void AgregarArticulo(Articulo objetoArticulo)
        {
            objetoArticulo.Id = _contadorID++;
            _articulosRegistrados.Add(objetoArticulo);
        }

        public Articulo ObtenerArticuloPorId(int idArticulo)
        {
            foreach (Articulo objeto in _articulosRegistrados)
            {
                if (objeto.Id == idArticulo)
                {
                    return objeto;
                }
            }
            return null;
        }

        public Articulo ObtenerArticuloPorNombre(string nombre)
        {
            if (string.IsNullOrWhiteSpace(nombre))
            {
                return null;
            }
            foreach (Articulo articulo in _articulosRegistrados)
            {
                if (articulo.NombreArticulo.Equals(nombre, System.StringComparison.OrdinalIgnoreCase))
                {
                    return articulo;
                }
            }
            return null;
        }

        public List<Articulo> ObtenerTodosArticulos()
        {
            return _articulosRegistrados;   
        }

        public void ActualizarArticulo(Articulo objetoArticulo)
        {
            foreach (Articulo articuloExistente in _articulosRegistrados)
            {
                if (articuloExistente.Id == objetoArticulo.Id)
                { 
                    articuloExistente.NombreArticulo = objetoArticulo.NombreArticulo;
                    return;
                }
            }
            throw new KeyNotFoundException($"No se encontró el artículo ID: {objetoArticulo.Id}");
        }

        public void EliminarArticulo(int idArticulo)
        {
            Articulo eliminar = ObtenerArticuloPorId(idArticulo);
            if (eliminar == null)
            {
                throw new KeyNotFoundException($"No se encontró el artículo con ID: {idArticulo}");
            }
            _articulosRegistrados.Remove(eliminar);
        }

        public bool ExisteArticulo(int idArticulo)
        {
            return ObtenerArticuloPorId(idArticulo) != null;
        }
    }
}
