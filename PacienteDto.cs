using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SGCMO_MDB104
{
    internal class PacienteDto
    {
        private int id_Paciente;
        public int ID_Paciente
        {
            get { return id_Paciente; }
            set { id_Paciente = value; }
        }
        private string nombre;
        public string Nombre
        {
            get { return nombre; }
            set { nombre = value; }
        }
        private string apellido;
        public string Apellido
        {
            get { return apellido; }
            set { apellido = value; }
        }
        private DateTime fechaNacimiento;
        public DateTime FechaNacimiento
        {
            get { return fechaNacimiento; }
            set { fechaNacimiento = value; }
        }
        private int telefono;
        public int Telefono
        {
            get { return telefono; }
            set { telefono = value; }
        }
        private string correo;
        public string Correo
        {
            get { return correo; }
            set { correo = value; }
        }

    }
}
