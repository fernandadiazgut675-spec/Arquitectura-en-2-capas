using Arquitectura_en_2_capas.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Arquitectura_en_2_capas.Data
{
    internal class AlumnoRepository
    {
        private List<Alumno> alumnos=new List<Alumno>();
        public void Agregar(Alumno alumno)
        {
            alumnos.Add(alumno);
        }
        public List<Alumno> ObtenerTodos()
        {
            return alumnos;
        }

        public Alumno? BuscarMatricula(string matricula)
        {
            return alumnos.FirstOrDefault(a => a.Matricula!= null && a.Matricula.Equals(matricula, StringComparison.OrdinalIgnoreCase));
        }
    }

}
