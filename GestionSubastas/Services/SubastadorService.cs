using GestionSubastas.Repositories;
using GestionSubastas.Models.Entities;
using System;
using System.Collections.Generic;

namespace GestionSubastas.Services
{
    public class SubastadorService
    {
        private SubastadorRepository _subastadorRepository;

        public SubastadorService()
        {
            _subastadorRepository = new SubastadorRepository();
        }

        public bool CrearSubastador(Subastador objetoSubastador)
        {
            Subastador existente = _subastadorRepository.ObtenerPorUsuario(objetoSubastador.UserName);
            if (existente != null)
            {
                return false; 
            }
            _subastadorRepository.AgregarSubastador(objetoSubastador);
            return true;
        }

        public Subastador ObtenerSubastadorPorId(int id)
        {
            return _subastadorRepository.ObtenerSubastadorPorId(id);
        }

        public List<Subastador> ObtenerTodosSubastadores()
        {
            return _subastadorRepository.ObtenerTodosSubastadores();
        }

        public Subastador ObtenerSubastadorPorUsuario(string userName)
        {
            return _subastadorRepository.ObtenerPorUsuario(userName);
        }

        public bool ExisteSubastador(int idSubastador)
        {
            return _subastadorRepository.ExisteSubastador(idSubastador);
        }

        public bool ActualizarSubastador(Subastador objetoSubastador)
        {
            try
            {
                _subastadorRepository.ActualizarSubastador(objetoSubastador);
                return true;
            }
            catch (KeyNotFoundException)
            {
                return false;
            }
        }

        public bool EliminarSubastador(int idSubastador)
        {
            if (!ExisteSubastador(idSubastador))
            {
                return false;
            }
            _subastadorRepository.EliminarSubastador(idSubastador);
            return true;
        }
    }
}
