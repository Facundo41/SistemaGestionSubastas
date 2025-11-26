using GestionSubastas.Models.Entities;
using GestionSubastas.Services;
using GestionSubastas.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using GestionSubastas.Views;


namespace GestionSubastas.Controllers
{
    public class PostorController
    {
        private PostorService _postorService;

        public PostorController()
        {
            _postorService = new PostorService();
        }
        
        public bool CrearPostor(string userName, string password)
        {
            Postor nuevoPostor = new Postor(userName, password); 
            return _postorService.CrearPostor(nuevoPostor);
        }

        public List<Postor> ObtenerTodosPostores()
        {
            return _postorService.ObtenerTodosPostores();
        }

        public Postor ObtenerPostorPorId(int id)
        {
            return _postorService.ObtenerPostorPorId(id);
        }

        public Postor ObtenerPostorPorUsuario(string userName)
        {
            return _postorService.ObtenerPostorPorUsuario(userName);
        }

        public bool ActualizarPostor(int idPostor, string nuevoUserName, string nuevaPassword)
        {
            Postor postorModificado = new Postor(idPostor, nuevoUserName, nuevaPassword);
            return _postorService.ActualizarPostor(postorModificado);
        }

        public bool EliminarPostor(int idPostor)
        {
            return _postorService.EliminarPostor(idPostor);
        }

        public bool ExistePostor(int idPostor)
        {
            return _postorService.ExistePostor(idPostor);
        }
    }
}