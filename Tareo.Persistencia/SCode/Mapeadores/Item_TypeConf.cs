using Tareo.Dominio.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tareo.Persistencia.Mapeadores
{
    public class Item_TypeConf : IEntityTypeConfiguration<Item>
    {
        public void Configure(EntityTypeBuilder<Item> builder)
        {
            //key and properties
            builder.ToTable("Item");
            builder.HasKey(ba => ba.Id);
            builder.Property(ba => ba.RowVersion).IsRowVersion().IsConcurrencyToken(true);
        }
    }
}
