using GestionSubastas.Models.Entities;
using GestionSubastas.Repositories;
using System;
using System.Collections.Generic;

namespace GestionSubastas.Services
{
    public class PostorService
    {
        private PostorRepository _postorRepository;

        public PostorService()
        {
            _postorRepository = new PostorRepository();
        }

        public bool CrearPostor(Postor objetoPostor)
        {
            Postor existente = _postorRepository.ObtenerPostorPorUsuario(objetoPostor.UserName);
            if (existente != null)
            {
                return false;
            }
            _postorRepository.AgregarPostor(objetoPostor);
            return true;
        }

        public Postor ObtenerPostorPorId(int id)
        {
            return _postorRepository.ObtenerPostorPorId(id);
        }

        public List<Postor> ObtenerTodosPostores()
        {
            return _postorRepository.ObtenerTodosPostores();
        }

        public Postor ObtenerPostorPorUsuario(string userName)
        {
            return _postorRepository.ObtenerPostorPorUsuario(userName);
        }

        public bool ExistePostor(int idPostor)
        {
            return _postorRepository.ExistePostor(idPostor);
        }

        public bool ActualizarPostor(Postor objetoPostor)
        {
            try
            {
                _postorRepository.ActualizarPostor(objetoPostor);
                return true;
            }
            catch (KeyNotFoundException)
            {
                return false;
            }
        }

        public bool EliminarPostor(int idPostor)
        {
            if (!ExistePostor(idPostor))
            {
                return false;
            }
            _postorRepository.EliminarPostor(idPostor);
            return true;
        }
    }
}


