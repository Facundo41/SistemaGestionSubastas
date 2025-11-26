using GestionSubastas.Repositories;
using GestionSubastas.Models.Entities;
using System;
using System.Collections.Generic;

namespace GestionSubastas.Services
{
    public class SubastaService
    {
        private SubastaRepository _subastaRepository;
        private PostorRepository _postorRepository;

        public SubastaService()
        {
            _subastaRepository = new SubastaRepository();
            _postorRepository = new PostorRepository();
        }

        public bool CrearSubasta(Subasta objetoSubasta)
        {
            _subastaRepository.AgregarSubasta(objetoSubasta);
            return true;
        }

        public Subasta? ObtenerSubastaPorId(int id)
        {
            return _subastaRepository.ObtenerSubastaPorId(id);
        }

        public List<Subasta> ObtenerTodasSubastas()
        {
            return _subastaRepository.ObtenerTodasSubastas();
        }

        public bool ActualizarSubasta(Subasta objetoSubasta)
        {
            try
            {
                _subastaRepository.ActualizarSubasta(objetoSubasta);
                return true;
            }
            catch (KeyNotFoundException)
            {
                return false;
            }
        }

        public bool EliminarSubasta(int idSubasta)
        {
            try
            {
                _subastaRepository.EliminarSubasta(idSubasta);
                return true;
            }
            catch (KeyNotFoundException)
            {
                return false;
            }
        }

        public bool RealizarPuja(int subastaId, int postorId)
        {
            Subasta? subasta = _subastaRepository.ObtenerSubastaPorId(subastaId);
            Postor? postor = _postorRepository.ObtenerPostorPorId(postorId);

            if (subasta == null)
            {
                throw new KeyNotFoundException("Subasta no encontrada.");
            }
            if (postor == null)
            {
                throw new KeyNotFoundException("Postor no encontrado.");
            }

            try
            {
                subasta.Pujar(postor);
                _subastaRepository.ActualizarSubasta(subasta);
                return true;
            }
            catch (InvalidOperationException)
            {
                throw;
            }
        }

        public Postor? IntentarDeterminarGanador(int subastaId)
        {
            Subasta? subasta = _subastaRepository.ObtenerSubastaPorId(subastaId);

            if (subasta == null)
            {
                return null;
            }

            try
            {
                Postor? ganador = subasta.DeterminarGanador();
                return ganador;
            }
            catch (InvalidOperationException)
            {
                return null; 
            }
        }
    }
}