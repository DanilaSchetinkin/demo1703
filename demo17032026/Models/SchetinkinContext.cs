using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace demo17032026.Models;

public partial class SchetinkinContext : DbContext
{
    public SchetinkinContext()
    {
    }

    public SchetinkinContext(DbContextOptions<SchetinkinContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Articul> Articuls { get; set; }

    public virtual DbSet<Category> Categories { get; set; }

    public virtual DbSet<Order> Orders { get; set; }

    public virtual DbSet<Orderarticul> Orderarticuls { get; set; }

    public virtual DbSet<Pickpoint> Pickpoints { get; set; }

    public virtual DbSet<Postavshik> Postavshiks { get; set; }

    public virtual DbSet<Proizvoditel> Proizvoditels { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<Status> Statuses { get; set; }

    public virtual DbSet<Tovar> Tovars { get; set; }

    public virtual DbSet<Tovarname> Tovarnames { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseNpgsql("host=192.168.2.18;port=5432;Username=schetinkin;Database=schetinkin;password=81427");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Articul>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("newtable_pk");

            entity.ToTable("articul");

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.ArticulName).HasColumnName("articul_name");
        });

        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("category_pk");

            entity.ToTable("category");

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.CategoryName).HasColumnName("category_name");
        });

        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("order_pk");

            entity.ToTable("Order");

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.Code).HasColumnName("code");
            entity.Property(e => e.DateOrder)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("date_order");
            entity.Property(e => e.DeleviryDate)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("deleviry_date");
            entity.Property(e => e.Pickpoint).HasColumnName("pickpoint");
            entity.Property(e => e.Status).HasColumnName("status");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.PickpointNavigation).WithMany(p => p.Orders)
                .HasForeignKey(d => d.Pickpoint)
                .HasConstraintName("order_pickpoint_fk");

            entity.HasOne(d => d.StatusNavigation).WithMany(p => p.Orders)
                .HasForeignKey(d => d.Status)
                .HasConstraintName("order_status_fk");

            entity.HasOne(d => d.User).WithMany(p => p.Orders)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("order_user_fk");
        });

        modelBuilder.Entity<Orderarticul>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("orderarticul");

            entity.Property(e => e.Articul).HasColumnName("articul");
            entity.Property(e => e.Order).HasColumnName("order");

            entity.HasOne(d => d.ArticulNavigation).WithMany()
                .HasForeignKey(d => d.Articul)
                .HasConstraintName("orderarticul_articul_fk");

            entity.HasOne(d => d.OrderNavigation).WithMany()
                .HasForeignKey(d => d.Order)
                .HasConstraintName("orderarticul_order_fk");
        });

        modelBuilder.Entity<Pickpoint>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pickpoint_pk");

            entity.ToTable("pickpoint");

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.City).HasColumnName("city");
            entity.Property(e => e.Home).HasColumnName("home");
            entity.Property(e => e.Index).HasColumnName("index");
            entity.Property(e => e.Street).HasColumnName("street");
        });

        modelBuilder.Entity<Postavshik>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("postavshik_pk");

            entity.ToTable("postavshik");

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.PostavshikName).HasColumnName("postavshik_name");
        });

        modelBuilder.Entity<Proizvoditel>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("proizvoditel_pk");

            entity.ToTable("proizvoditel");

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.ProizvoditelName).HasColumnName("proizvoditel_name");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("role_pk");

            entity.ToTable("Role");

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.RoleName).HasColumnName("role_name");
        });

        modelBuilder.Entity<Status>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("status_pk");

            entity.ToTable("status");

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.Statusname).HasColumnName("statusname");
        });

        modelBuilder.Entity<Tovar>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("tovar_pk");

            entity.ToTable("tovar");

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.Articul).HasColumnName("articul");
            entity.Property(e => e.CategoryName).HasColumnName("category_name");
            entity.Property(e => e.Cost).HasColumnName("cost");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.Ed).HasColumnName("ed");
            entity.Property(e => e.Image).HasColumnName("image");
            entity.Property(e => e.Postavshik).HasColumnName("postavshik");
            entity.Property(e => e.ProizvoditelName).HasColumnName("proizvoditel_name");
            entity.Property(e => e.Sale).HasColumnName("sale");
            entity.Property(e => e.Sklad).HasColumnName("sklad");
            entity.Property(e => e.TovarName).HasColumnName("tovar_name");

            entity.HasOne(d => d.ArticulNavigation).WithMany(p => p.Tovars)
                .HasForeignKey(d => d.Articul)
                .HasConstraintName("tovar_articul_fk");

            entity.HasOne(d => d.CategoryNameNavigation).WithMany(p => p.Tovars)
                .HasForeignKey(d => d.CategoryName)
                .HasConstraintName("tovar_category_fk");

            entity.HasOne(d => d.PostavshikNavigation).WithMany(p => p.Tovars)
                .HasForeignKey(d => d.Postavshik)
                .HasConstraintName("tovar_postavshik_fk");

            entity.HasOne(d => d.ProizvoditelNameNavigation).WithMany(p => p.Tovars)
                .HasForeignKey(d => d.ProizvoditelName)
                .HasConstraintName("tovar_proizvoditel_fk");

            entity.HasOne(d => d.TovarNameNavigation).WithMany(p => p.Tovars)
                .HasForeignKey(d => d.TovarName)
                .HasConstraintName("tovar_tovarname_fk");
        });

        modelBuilder.Entity<Tovarname>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("tovarname_pk");

            entity.ToTable("tovarname");

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.TovarName).HasColumnName("tovar_name");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("user_pk");

            entity.ToTable("User");

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.Fio).HasColumnName("fio");
            entity.Property(e => e.Login).HasColumnName("login");
            entity.Property(e => e.Password).HasColumnName("password");
            entity.Property(e => e.RoleId).HasColumnName("role_id");

            entity.HasOne(d => d.Role).WithMany(p => p.Users)
                .HasForeignKey(d => d.RoleId)
                .HasConstraintName("user_role_fk");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
