using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionSubastas.Models.Entities
{
    public class Subasta
    {
        private int _idSubasta;
        private readonly List<Postor> _participantes;
        private Subastador _subastador;
        private Articulo _articulo;
        private Postor? _postorGanador;
        private readonly decimal _pujaInicial;
        private readonly decimal _pujaAumento;
        private decimal _montoTotal;
        private DateTime _fechaYHoraInicial;
        private TimeSpan _duracion;


        public Subasta(int id, Subastador subastador, Articulo articulo, decimal pujaAumento, TimeSpan duracion)
        {
            _idSubasta = id;
            _subastador = subastador;
            _articulo = articulo;
            _pujaInicial = articulo.PrecioBase;
            _pujaAumento = pujaAumento;
            _postorGanador = null;
            _duracion = duracion;
            _montoTotal = _pujaInicial;
            _participantes = new List<Postor>();
            _fechaYHoraInicial = DateTime.Now;
        }

        public Subasta(Subastador subastador, Articulo articulo, decimal pujaAumento, TimeSpan duracion)
        {
            _subastador = subastador;
            _articulo = articulo;
            _pujaInicial = articulo.PrecioBase;
            _pujaAumento = pujaAumento;
            _postorGanador = null;
            _duracion = duracion;
            _montoTotal = _pujaInicial;
            _participantes = new List<Postor>();
            _fechaYHoraInicial = DateTime.Now;
        }

        public int Id
        {
            get { return _idSubasta; }
            set
            {
                _idSubasta = value;
            }
        }

        public List<Postor> Participantes
        {
            get
            {
                return _participantes;
            }
        }

        public Subastador Subastador
        {
            get
            {
                return _subastador;
            }
        }

        public Articulo Articulo
        {
            get
            {
                return _articulo;
            }
        }

        public Postor? PostorGanador
        {
            get
            {
                return _postorGanador;
            }
            private set
            {
                _postorGanador = value;
            }
        }

        public decimal PujaInicial
        {
            get
            {
                return _pujaInicial;
            }
        }

        public decimal PujaAumento
        {
            get
            {
                return _pujaAumento;
            }
        }

        public DateTime FechaYHoraInicial
        {
            get
            {
                return _fechaYHoraInicial;
            }
        }

        public TimeSpan Duracion
        {
            get
            {
                return _duracion;
            }
        }

        public DateTime HoraFin
        {
            get
            {
                return _fechaYHoraInicial.Add(_duracion);
            }
        }

        public decimal MontoTotal
        {
            get
            {
                return _montoTotal;
            }
            set
            {
                _montoTotal = value;
            }
        }


        public bool ExistePostor(Postor objetoPostor)
        {
            foreach (Postor participante in _participantes)
            {
                if (participante.Id == objetoPostor.Id)
                {
                    return true;
                }
            }
            return false;
        }

        public bool IngresarPostor(Postor postor)
        {
            if (ExistePostor(postor))
            {
                return false;
            }

            _participantes.Add(postor);
            return true;
        }

        private Postor? ObtenerPostorPorId(int idPostor)
        {
            foreach (Postor participante in _participantes)
            {
                if (participante.Id == idPostor)
                {
                    return participante;
                }
            }
            return null;
        }

        public bool EliminarPostor(int idPostor)
        {
            Postor? eliminarParticipante = ObtenerPostorPorId(idPostor);
            if (eliminarParticipante == null)
            {
                return false;
            }
            _participantes.Remove(eliminarParticipante);
            return true;
        }



        public void Pujar(Postor postor)
        {
            if (DateTime.Now >= HoraFin)
            {
                throw new InvalidOperationException("La subasta ha finalizado, no se pueden aceptar más pujas.");
            }

            decimal nuevoMonto = MontoTotal + PujaAumento;
            MontoTotal = nuevoMonto;
            PostorGanador = postor;
            IngresarPostor(postor);
        }

        public Postor? DeterminarGanador()
        {
            if (DateTime.Now < HoraFin)
            {
                throw new InvalidOperationException("La subasta aún no ha finalizado.");
            }
            return PostorGanador;
        }

        public override string ToString()
        {
            string nombreGanador = PostorGanador?.UserName ?? "Nadie";

            return $"Subasta ID: {Id} \n Artículo: {Articulo.NombreArticulo} \n Monto Actual: {MontoTotal:C} \n Ganador Actual: {nombreGanador} \n Inició: {FechaYHoraInicial:g} \n Participantes: {Participantes.Count}";
        }

    }
}  