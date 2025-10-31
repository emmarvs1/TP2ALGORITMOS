using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaUsuarios.Clases
{
    public class Usuario
    {
        public int ID { get; set; }
        public string UsuarioNombre { get; set; }         // Nombre de usuario
        public string CorreoElectronico { get; set; }     // Email
        public string Contraseña { get; set; }            // Contraseña (cifrada o hash)
        public string Rol { get; set; }                   // “Administrador” o “Usuario”
        public string Nombre { get; set; }                // Nombre real
        public string Apellido { get; set; }              // Apellido
        public bool Activo { get; set; }                  // Habilitado o no
    }
}