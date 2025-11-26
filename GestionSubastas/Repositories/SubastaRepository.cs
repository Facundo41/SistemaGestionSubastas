using GestionSubastas.Models.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace GestionSubastas.Repositories
{
    public class SubastaRepository
    {
        private List<Subasta> _subastasRegistradas;
        private static int _contadorID = 1;

        public SubastaRepository()
        {
            _subastasRegistradas = new List<Subasta>();
        }

        public void AgregarSubasta(Subasta objetoSubasta)
        {
            if (objetoSubasta.Id == 0)
            {
                objetoSubasta.Id = _contadorID++;
            }
            _subastasRegistradas.Add(objetoSubasta);
        }

        public Subasta? ObtenerSubastaPorId(int idSubasta)
        {
            foreach (Subasta objeto in _subastasRegistradas)
            {
                if (objeto.Id == idSubasta)
                {
                    return objeto;
                }
            }
            return null;
        }

        public List<Subasta> ObtenerTodasSubastas()
        {
            return _subastasRegistradas;
        }

        public void ActualizarSubasta(Subasta objetoSubasta)
        {
            int indiceParaReemplazar = -1;
            int contador = 0;

            foreach (Subasta subastaExistente in _subastasRegistradas)
            {
                if (subastaExistente.Id == objetoSubasta.Id)
                {
                    indiceParaReemplazar = contador;
                    break;
                }
                contador++;
            }

            if (indiceParaReemplazar == -1)
            {
                throw new KeyNotFoundException($"No se encontró la subasta ID: {objetoSubasta.Id} para actualizar.");
            }

            _subastasRegistradas[indiceParaReemplazar] = objetoSubasta;
        }

        public void EliminarSubasta(int idSubasta)
        {
            Subasta? eliminar = ObtenerSubastaPorId(idSubasta);

            if (eliminar == null)
            {
                throw new KeyNotFoundException($"No se encontró la subasta con ID: {idSubasta} para eliminar.");
            }
            _subastasRegistradas.Remove(eliminar);
        }

        public bool ExisteSubasta(int idSubasta)
        {
            return ObtenerSubastaPorId(idSubasta) != null;
        }

    }
}