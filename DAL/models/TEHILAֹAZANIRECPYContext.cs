using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace DAL.models
{
    public partial class TEHILAֹAZANIRECPYContext : DbContext
    {
        public TEHILAֹAZANIRECPYContext()
        {
        }

        public TEHILAֹAZANIRECPYContext(DbContextOptions<TEHILAֹAZANIRECPYContext> options)
            : base(options)
        {
        }

        public virtual DbSet<Ingidien> Ingidiens { get; set; } = null!;
        public virtual DbSet<IngridensRecpy> IngridensRecpies { get; set; } = null!;
        public virtual DbSet<Recpy> Recpies { get; set; } = null!;
        public virtual DbSet<User> Users { get; set; } = null!;

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see http://go.microsoft.com/fwlink/?LinkId=723263.
                optionsBuilder.UseSqlServer("Server=kitotSrv\\sql;Database=TEHILAֹ-AZANI-RECPY;Trusted_Connection=True;TrustServerCertificate=True;");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Ingidien>(entity =>
            {
                entity.ToTable("Ingidien");

                entity.Property(e => e.Name)
                    .HasMaxLength(50)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<IngridensRecpy>(entity =>
            {
                entity.HasKey(e => e.CodeIngridensRespy);

                entity.ToTable("ingridensRecpy");

                entity.Property(e => e.Amount)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.HasOne(d => d.CodeIngrdiensNavigation)
                    .WithMany(p => p.IngridensRecpies)
                    .HasForeignKey(d => d.CodeIngrdiens)
                    .HasConstraintName("FK_ingridensRecpy_Ingridiens");

                entity.HasOne(d => d.CodeRespyNavigation)
                    .WithMany(p => p.IngridensRecpies)
                    .HasForeignKey(d => d.CodeRespy)
                    .HasConstraintName("FK_ingridensRecpy_recepy");
            });

            modelBuilder.Entity<Recpy>(entity =>
            {
                entity.HasKey(e => e.CodeRespy)
                    .HasName("PK_recepies");

                entity.ToTable("recpy");

                entity.Property(e => e.Disscrib)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.Img)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("img");

                entity.Property(e => e.Instructions)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.Levels)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.Meels)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.Name)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.Time)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.HasOne(d => d.CodeNavigation)
                    .WithMany(p => p.Recpies)
                    .HasForeignKey(d => d.Code)
                    .HasConstraintName("FK_recepy_Users");
            });

            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(e => e.Code);

                entity.Property(e => e.FirstName)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.LastName)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.Mail)
                    .HasMaxLength(50)
                    .IsUnicode(false);
            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
