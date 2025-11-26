using GestionSubastas.Models.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace GestionSubastas.Repositories
{
    public class SubastadorRepository
    {
        private static List<Subastador> _subastadoresRegistrados = new List<Subastador>();
        private static int _contadorID = 1;

        public SubastadorRepository()
        {

        }

        public void AgregarSubastador(Subastador objetoSubastador)
        {
            objetoSubastador.Id = _contadorID++;
            _subastadoresRegistrados.Add(objetoSubastador);
        }

        public Subastador ObtenerSubastadorPorId(int idSubastador)
        {
            foreach (Subastador objeto in _subastadoresRegistrados)
            {
                if (objeto.Id == idSubastador)
                {
                    return objeto;
                }
            }
            return null;
        }

        public Subastador ObtenerPorUsuario(string user)
        {
            if (string.IsNullOrEmpty(user))
            {
                return null;
            }
            foreach (Subastador subastador in _subastadoresRegistrados)
            {
                if (subastador.UserName == user)
                {
                    return subastador;
                }
            }
            return null;
        }

        public List<Subastador> ObtenerTodosSubastadores()
        {
            return _subastadoresRegistrados;
        }

        public void ActualizarSubastador(Subastador objetoSubastador)
        {
            foreach (Subastador subastadorExistente in _subastadoresRegistrados)
            {
                if (subastadorExistente.Id == objetoSubastador.Id)
                {
                    subastadorExistente.UserName = objetoSubastador.UserName;
                    subastadorExistente.Password = objetoSubastador.Password;
                    return;
                }
            }
            throw new KeyNotFoundException($"No se encontró el subastador ID: {objetoSubastador.Id}");
        }

        public void EliminarSubastador(int idSubastador)
        {
            Subastador eliminar = ObtenerSubastadorPorId(idSubastador);
            if (eliminar == null)
            {
                throw new KeyNotFoundException($"No se encontró el subastador con ID: {idSubastador}");
            }
            _subastadoresRegistrados.Remove(eliminar);
        }

        public bool ExisteSubastador(int idSubastador)
        {
            return ObtenerSubastadorPorId(idSubastador) != null;
        }
    }
}
