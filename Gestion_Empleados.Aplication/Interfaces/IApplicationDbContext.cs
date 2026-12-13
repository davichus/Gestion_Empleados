using Gestion_Empleados.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Gestion_Empleados.Aplication.Interfaces
{
   public interface IApplicationDbContext
    {
        DbSet<Departamento> Departamentos { get; }
        DbSet<Empleado> Empleados { get; }

        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);

    }
}
