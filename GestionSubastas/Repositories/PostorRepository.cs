using GestionSubastas.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace GestionSubastas.Repositories
{
    public class PostorRepository
    {
        private static List<Postor> _participantesRegistrados = new List<Postor>();
        private static int _contadorID = 1;

        public PostorRepository()
        {
        }

        public void AgregarPostor(Postor objetoPostor)
        {
            objetoPostor.Id = _contadorID++;
            _participantesRegistrados.Add(objetoPostor);
        }

        public Postor? ObtenerPostorPorId(int idPostor)
        {
            foreach (Postor objeto in _participantesRegistrados)
            {
                if (objeto.Id == idPostor)
                {
                    return objeto;
                }
            }
            return null;
        }

        public Postor ObtenerPostorPorUsuario(string user)
        {
            if (string.IsNullOrWhiteSpace(user))
            {
                return null; 
            }
            foreach (Postor postor in _participantesRegistrados)
            {
                if (postor.UserName == user)
                {
                    return postor;
                }
            }
            return null;
        }

        public List<Postor> ObtenerTodosPostores()
        {
            return _participantesRegistrados;
        }

        public void ActualizarPostor(Postor objetoPostor)
        {
            foreach (Postor postorExistente in _participantesRegistrados)
            {
                if (postorExistente.Id == objetoPostor.Id)
                {
                    postorExistente.UserName = objetoPostor.UserName;
                    postorExistente.Password = objetoPostor.Password;
                    return;
                }
            }
            throw new KeyNotFoundException($"No se encontró el postor ID: {objetoPostor.Id}");
        }

        public void EliminarPostor(int idPostor)
        {
            Postor eliminar = ObtenerPostorPorId(idPostor);
            if (eliminar == null)
            {
                throw new KeyNotFoundException($"No se encontró el postor con ID: {idPostor}");
            }
            _participantesRegistrados.Remove(eliminar);
        }

        public bool ExistePostor(int idPostor)
        {
            return ObtenerPostorPorId(idPostor) != null;
        }
    }
}
  