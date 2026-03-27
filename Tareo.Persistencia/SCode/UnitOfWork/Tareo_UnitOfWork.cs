namespace Tareo.Persistencia.UnitOfWork
{
    using Core.Persistencia.UnidadDeTrabajo;
    using Tareo.Dominio.Entidades;
    using Tareo.Persistencia.Mapeadores;
    using Microsoft.EntityFrameworkCore;
    using System.Linq;
    using System.Linq.Expressions;

    public class Tareo_UnitOfWork : UnitOfWork
    {
        public Tareo_UnitOfWork(DbContextOptions<Tareo_UnitOfWork> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Configuraciones generales (removiendo borrado en cascada)
            foreach (var relationship in modelBuilder.Model.GetEntityTypes().SelectMany(e => e.GetForeignKeys()))
            {
                relationship.DeleteBehavior = DeleteBehavior.Restrict;
            }

            //Mapeadores
            modelBuilder.ApplyConfiguration(new Item_TypeConf());
            modelBuilder.ApplyConfiguration(new Persona_TypeConf());

            // Mapeadores SISBAL
            modelBuilder.ApplyConfiguration(new UbicacionBalanza_TypeConf());
            modelBuilder.ApplyConfiguration(new Material_TypeConf());
            modelBuilder.ApplyConfiguration(new UbicacionMaterial_TypeConf());
            modelBuilder.ApplyConfiguration(new Conductor_TypeConf());
            modelBuilder.ApplyConfiguration(new Vehiculo_TypeConf());
            modelBuilder.ApplyConfiguration(new Pesaje_TypeConf());
            modelBuilder.ApplyConfiguration(new ConfiguracionMaterial_TypeConf());
            modelBuilder.ApplyConfiguration(new ConfiguracionSistema_TypeConf());
            modelBuilder.ApplyConfiguration(new PantallaModo_TypeConf());
            modelBuilder.ApplyConfiguration(new Usuario_TypeConf());







            // Global Query Filters y Bulk Configuration (Solo ver Entidades Activas)
            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                var t = entityType.ClrType;

                // Configuracion Bulk: Limitar tamaño de strings de auditoria para no usar nvarchar(max)
                var props = entityType.GetProperties();
                foreach (var property in props)
                {
                    if (property.Name == "USER_CREACION" || property.Name == "USER_MODIFICACION")
                    {
                        property.SetMaxLength(50);
                        property.SetIsUnicode(false); // varchar
                    }
                }

                // Global Filter: Entity Generico
                if (typeof(Core.Dominio.Entidades.Entity).IsAssignableFrom(t))
                {
                    var param = Expression.Parameter(t, "e");
                    var prop = Expression.Property(param, "ESTADO");
                    var lambda = Expression.Lambda(Expression.Equal(prop, Expression.Constant(true)), param);
                    modelBuilder.Entity(t).HasQueryFilter(lambda);
                }
                // Global Filter: EntityReporte Generico
                /*else if (typeof(Core.Dominio.Entidades.EntityReporte).IsAssignableFrom(t))
                {
                    var param = Expression.Parameter(t, "e");                
                    var prop = Expression.Property(param, "ESTADO");                   
                    var lambda = Expression.Lambda(Expression.Equal(prop, Expression.Constant(true)), param);
                    modelBuilder.Entity(t).HasQueryFilter(lambda);
                }*/
            }

            /**
             * Hay un detalle en el funcionamiento de los RowVersion, cuando se actualiza un registro no se cambia al siguiente
             * Rowversion del registro, si no se actualiza al siguiente Rowversion de todos los registros
             * */
            
        }
    }
}
