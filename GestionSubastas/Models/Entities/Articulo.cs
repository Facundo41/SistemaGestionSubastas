using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionSubastas.Models.Entities
{
    public class Articulo
    {
        private int _id;
        private string _nombreArticulo;
        private decimal _precioBase;

        public Articulo(string nombreArticulo, decimal precioBase)
        {
            this.NombreArticulo = nombreArticulo;
            this.PrecioBase = precioBase;
        }

        public Articulo()
        {

        }

        public int Id
        {
            get
            {
                return _id;
            }
            set
            {
                _id = value;
            }
        }

        public string NombreArticulo
        {
            get
            {
                return _nombreArticulo;
            }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    _nombreArticulo = value; 
                }
                else
                {
                    throw new ArgumentException("El nombre del artículo no puede ser nulo o tener espacios.");
                }
            }
        } 
          
        public decimal PrecioBase
        {
            get
            {
                return _precioBase;
            }
            set
            {
                if (value > 0)
                {
                    _precioBase = value;
                }
                else
                {
                    throw new ArgumentException("El precio base debe ser mayor a cero.");
                }
            }
        }

        public override string ToString()
        {
            return $"ID: {Id} Artículo: {NombreArticulo} Precio Base: {PrecioBase:C2}";
        }
    }
}
