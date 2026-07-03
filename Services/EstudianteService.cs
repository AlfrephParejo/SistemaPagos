using SistemaPagos.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using System.Runtime.CompilerServices;

namespace SistemaPagos.Services
{
    public class EstudianteService
    {

        private List<Estudiante> estudiantes = new();


        private int siguienteId = 1;

        //metodo para agregar un nuevo estudiante
        public void Agregar(Estudiante estudiante)
        {
            estudiante.Id = siguienteId++;
            estudiantes.Add(estudiante);
        }


        //lista para guardar estudiantes
        public List<Estudiante> ObtenerTodos()
        {
            return estudiantes;
        }

        // metodo para buscar estudiantes por ID
        public Estudiante ObtenerPorId(int id)
        {
            // en esta linea usamos LINQ y una expresion lambda
            return estudiantes.FirstOrDefault(e => e.Id == id);

        }

        // este metodo devuelve un entero INT
        public int CantidadEstudiantes()
        {
            return estudiantes.Count();
        }

        //este metodo devuelve una expresion boleana 
        public bool ExisteEstudiante(int id)
        {
            return estudiantes.Any(e => e.Id == id);
        }

        // este metodo devuelve una coleccion ordenada por apellido
        public List<Estudiante> ObtenerOrdenados()
        {
            return estudiantes.OrderBy(e => e.Apellido).ToList();
        }
    }

}


