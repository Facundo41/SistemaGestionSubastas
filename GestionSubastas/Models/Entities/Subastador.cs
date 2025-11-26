using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionSubastas.Models.Entities
{
    public class Subastador
    {
        private int _id;
        private string _userName;
        private string _password;

        public Subastador(string userName, string password)
        {
            _userName = userName;
            _password = password; 
        }

        public Subastador(int id, string userName, string password)
        {
            _userName = userName;
            _password = password;
        }

        public Subastador(int id, string userName, string password, string rol)
        {
            Id = id;
            UserName = userName;
            Password = password;
            Rol = rol;
        }

        public Subastador() { }

        public string Rol { get; set; }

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

        public string UserName
        {
            get 
            { 
                return _userName; 
            }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    _userName = value;
                }
                else
                {
                    throw new ArgumentException("El nombre de usuario no puede ser nulo o tener espacios en blanco.", nameof(value));
                }
            }
        }

        public string Password
        {
            get
            {
                return _password;
            }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    _password = value;
                }
                else
                {
                    throw new ArgumentException("La contraseña no puede ser nula o consistir solo en espacios en blanco.", nameof(value));
                }
            }
        }

        public override string ToString()
        {
            return $"Postor ID: {Id} Nombre de Usuario: {UserName}";
        }
    }
}
