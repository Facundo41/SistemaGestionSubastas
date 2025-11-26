using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionSubastas.Models.Entities
{
    public class Postor
    {
        private int _id;
        private string _userName;
        private string _password;

        public Postor ()
        {

        }

        public Postor (string userName, string password)
        {
            _userName = userName;
            _password = password;
        }

        public Postor (int id, string userName, string password)
        {
            _id = id;
            _userName = userName;
            _password = password;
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

        public string UserName
        {
            get
            {
                return _userName;
            }
            set
            {
                if(!string.IsNullOrWhiteSpace(value))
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
                    throw new ArgumentException("La contraseña no puede ser nula o tener espacios en blanco.", nameof(value));
                }
            }
        }
        public override string ToString()
        {
            return $"ID: {Id} Usuario: {UserName}";
        }
    }
}


