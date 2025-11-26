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
    public  class SubastadorController
    {
        private SubastadorService _subastadorService;

        public SubastadorController()
        {
            _subastadorService = new SubastadorService();
        }

        public bool CrearSubastador(string userName, string password)
        {
            Subastador nuevoSubastador = new Subastador(userName, password);
            return _subastadorService.CrearSubastador(nuevoSubastador);
        }

        public List<Subastador> ObtenerTodosSubastadores()
        {
            return _subastadorService.ObtenerTodosSubastadores();
        }

        public Subastador ObtenerSubastadorPorId(int id)
        {
            return _subastadorService.ObtenerSubastadorPorId(id);
        }

        public Subastador ObtenerSubastadorPorUsuario(string userName)
        {
            return _subastadorService.ObtenerSubastadorPorUsuario(userName);
        }

        public bool ActualizarSubastador(int idSubastador, string nuevoUserName, string nuevaPassword)
        {
            Subastador subastadorModificado = new Subastador(idSubastador,nuevoUserName,nuevaPassword);
            return _subastadorService.ActualizarSubastador(subastadorModificado);
        }

        public bool EliminarSubastador(int idSubastador)
        {
            return _subastadorService.EliminarSubastador(idSubastador);
        }

        public bool ExisteSubastador(int idSubastador)
        {
            return _subastadorService.ExisteSubastador(idSubastador);
        }
    }
}
