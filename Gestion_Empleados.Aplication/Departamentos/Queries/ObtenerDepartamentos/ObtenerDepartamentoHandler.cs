using Gestion_Empleados.Aplication.Departamentos.DTOs;
using Gestion_Empleados.Aplication.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Gestion_Empleados.Aplication.Departamentos.Queries.ObtenerDepartamentos
{
    public class ObtenerDepartamentoHandler
    {
        public readonly IApplicationDbContext _context;

        public ObtenerDepartamentoHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<DepartamentoDto>> Handle()
        {
            return await _context.Departamentos
                .AsNoTracking()
                .Select(d => new DepartamentoDto
                {
                    Id = d.Id,
                    Nombre = d.Nombre,
                    Descripcion = d.Descripcion
                }
                ).ToListAsync();
        }
    }
}
