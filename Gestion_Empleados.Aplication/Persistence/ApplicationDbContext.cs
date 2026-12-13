using Gestion_Empleados.Aplication.Interfaces;
using Gestion_Empleados.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Gestion_Empleados.Aplication.Persitence
{
    public class ApplicationDbContext : DbContext, IApplicationDbContext
    {
        public ApplicationDbContext
            (DbContextOptions<ApplicationDbContext> options) 
            : base(options)
        {
        }


        public DbSet<Departamento> Departamentos => Set<Departamento>();

        public DbSet<Empleado> Empleados => Set<Empleado>();

        protected override void OnModelCreating(ModelBuilder moldelBuilder)
        {
            base.OnModelCreating(moldelBuilder);
            moldelBuilder.Entity<Departamento>(
                entity =>
                {
                    entity.ToTable("departamento");
                    entity.HasKey(e => e.Id);
                    entity.Property(d => d.Id)
                    .HasColumnName("id_departamento").ValueGeneratedOnAdd();

                    entity.Property(d => d.Nombre)
                    .HasColumnName("nombre_departamento").HasMaxLength(200);

                    entity.Property(d => d.Descripcion)
                    .HasColumnName("descripcion_departamento").HasMaxLength(200);

                }
                );
        }
    }
}
