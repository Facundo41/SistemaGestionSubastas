using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GestionSubastas.Models.Entities;
using GestionSubastas.Services;

namespace GestionSubastas.Controllers
{
    public class SubastaController
    {
        private SubastaService _subastaService;

        public SubastaController()
        {
            _subastaService = new SubastaService();
        }

        public bool CrearSubasta(Subastador subastador, Articulo articulo, decimal pujaAumento, TimeSpan duracion)
        {
            Subasta nuevaSubasta = new Subasta(subastador, articulo, pujaAumento, duracion);
            return _subastaService.CrearSubasta(nuevaSubasta);
        }

        public Subasta? ObtenerSubastaPorId(int id)
        {
            return _subastaService.ObtenerSubastaPorId(id);
        }

        public List<Subasta> ObtenerTodasSubastas()
        {
            return _subastaService.ObtenerTodasSubastas();
        }

        public bool ActualizarSubasta(Subasta objetoSubasta)
        {
            return _subastaService.ActualizarSubasta(objetoSubasta);
        }

        public bool EliminarSubasta(int idSubasta)
        {
            return _subastaService.EliminarSubasta(idSubasta);
        }

        public bool RealizarPuja(int subastaId, int postorId)
        {
            try
            {
                return _subastaService.RealizarPuja(subastaId, postorId);
            }
            catch (KeyNotFoundException ex)
            {
                throw new InvalidOperationException(ex.Message);
            }
        }

        public Postor? DeterminarGanador(int subastaId)
        {
            return _subastaService.IntentarDeterminarGanador(subastaId);
        }
    }
}