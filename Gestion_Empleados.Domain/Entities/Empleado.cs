using System;
using System.Collections.Generic;
using System.Text;

namespace Gestion_Empleados.Domain.Entities
{
   public class Empleado
    {
        public int Id { get; set; }
        public string Nombres { get; set; } = string.Empty;
        public string Apellidos { get; set; } = string.Empty;
        public string Correo { get; set; } = string.Empty;
        public decimal Salario { get; set; }
        public int DepartamentoId { get; set; }
        public Departamento? Departamento { get; set; }

    }
}
