using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace CK_Maintenance.Models.TopSoft;

public partial class TopSoftContext : DbContext
{
    public TopSoftContext()
    {
    }

    public TopSoftContext(DbContextOptions<TopSoftContext> options)
        : base(options)
    {
    }

    public virtual DbSet<CkMaintCategory> CkMaintCategories { get; set; }

    public virtual DbSet<CkMaintItem> CkMaintItems { get; set; }

    public virtual DbSet<CkMaintProblemType> CkMaintProblemTypes { get; set; }

    public virtual DbSet<CkMaintTicketsTran> CkMaintTicketsTrans { get; set; }

    public virtual DbSet<RptUser> RptUsers { get; set; }

    public virtual DbSet<RptUsers2> RptUsers2s { get; set; }

    public virtual DbSet<Storeuser> Storeusers { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=192.168.1.208;User ID=sa;Password=P@ssw0rd123;Database=TopSoft;Connect Timeout=150;Encrypt=False;TrustServerCertificate=True;ApplicationIntent=ReadWrite;MultiSubnetFailover=False;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<CkMaintCategory>(entity =>
        {
            entity.HasKey(e => e.CategoryId).HasName("PK__CK_Maint__19093A0B6AB9812A");

            entity.ToTable("CK_Maint_Categories");

            entity.Property(e => e.CategoryName).HasMaxLength(100);
        });

        modelBuilder.Entity<CkMaintItem>(entity =>
        {
            entity.HasKey(e => e.Serial).HasName("PK__CK_Maint__1A00E092F328A3C9");

            entity.ToTable("CK_Maint_Items");

            entity.Property(e => e.CreatedDateTime).HasColumnType("datetime");
            entity.Property(e => e.Createdby).HasMaxLength(255);
            entity.Property(e => e.Name).HasMaxLength(255);
            entity.Property(e => e.SerialNumber).HasMaxLength(80);
            entity.Property(e => e.UpdatedDateTime).HasColumnType("datetime");
        });

        modelBuilder.Entity<CkMaintProblemType>(entity =>
        {
            entity.HasKey(e => e.RequestTypeId).HasName("PK__CK_Maint__4D328B83F137F609");

            entity.ToTable("CK_Maint_ProblemTypes");

            entity.Property(e => e.Name).HasMaxLength(100);

            entity.HasOne(d => d.Category).WithMany(p => p.CkMaintProblemTypes)
                .HasForeignKey(d => d.CategoryId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CK_Maint_ProblemTypes_Category");
        });

        modelBuilder.Entity<CkMaintTicketsTran>(entity =>
        {
            entity.HasKey(e => e.Serial).HasName("PK__CK_Maint__1A00E0925237E38D");

            entity.ToTable("CK_Maint_TicketsTrans");

            entity.Property(e => e.BranchName).HasMaxLength(100);
            entity.Property(e => e.Comment).HasMaxLength(255);
            entity.Property(e => e.CreatedDateTime).HasColumnType("datetime");
            entity.Property(e => e.Createdby).HasMaxLength(255);
            entity.Property(e => e.FilePath).HasMaxLength(500);
            entity.Property(e => e.PhoneNumber).HasMaxLength(11);
            entity.Property(e => e.Problem).HasMaxLength(255);
            entity.Property(e => e.TransDate).HasColumnType("datetime");
            entity.Property(e => e.UpdatedDateTime).HasColumnType("datetime");
            entity.Property(e => e.Updatedby).HasMaxLength(255);
        });

        modelBuilder.Entity<RptUser>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("RptUsers");

            entity.Property(e => e.Category).HasMaxLength(255);
            entity.Property(e => e.CloudId).HasMaxLength(100);
            entity.Property(e => e.Company).HasMaxLength(255);
            entity.Property(e => e.Department).HasMaxLength(100);
            entity.Property(e => e.District)
                .HasMaxLength(255)
                .HasColumnName("district");
            entity.Property(e => e.Dmanager)
                .HasMaxLength(255)
                .HasColumnName("DManager");
            entity.Property(e => e.Email).HasMaxLength(255);
            entity.Property(e => e.Fmanager)
                .HasMaxLength(255)
                .HasColumnName("FManager");
            entity.Property(e => e.FranchiseTmt).HasColumnName("FranchiseTMT");
            entity.Property(e => e.Inventlocation).HasMaxLength(255);
            entity.Property(e => e.Password).HasMaxLength(255);
            entity.Property(e => e.RmsstoNumber)
                .HasMaxLength(255)
                .HasColumnName("RMSstoNumber");
            entity.Property(e => e.Role).HasMaxLength(100);
            entity.Property(e => e.Server).HasMaxLength(255);
            entity.Property(e => e.StoreIdcloud).HasMaxLength(100);
            entity.Property(e => e.Storenumber)
                .HasMaxLength(255)
                .HasColumnName("storenumber");
            entity.Property(e => e.Username).HasMaxLength(255);
            entity.Property(e => e.Username2).HasMaxLength(100);
        });

        modelBuilder.Entity<RptUsers2>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("RptUsers2");

            entity.Property(e => e.Category).HasMaxLength(255);
            entity.Property(e => e.Department).HasMaxLength(255);
            entity.Property(e => e.Dmanager)
                .HasMaxLength(255)
                .HasColumnName("DManager");
            entity.Property(e => e.Fmanager)
                .HasMaxLength(255)
                .HasColumnName("FManager");
            entity.Property(e => e.Password).HasMaxLength(255);
            entity.Property(e => e.Role).HasMaxLength(100);
            entity.Property(e => e.Server).HasMaxLength(255);
            entity.Property(e => e.Storenumber)
                .HasMaxLength(255)
                .HasColumnName("storenumber");
            entity.Property(e => e.Username).HasMaxLength(255);
        });

        modelBuilder.Entity<Storeuser>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Storeuse__7CC3769E56C18B49");

            entity.ToTable("Storeuser", tb => tb.HasTrigger("trg_StoreUser_SyncVersion"));

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.ArabicN).HasMaxLength(255);
            entity.Property(e => e.AssignedEmployee).HasMaxLength(255);
            entity.Property(e => e.BranchOwner).HasMaxLength(255);
            entity.Property(e => e.CloudId).HasMaxLength(100);
            entity.Property(e => e.Company).HasMaxLength(255);
            entity.Property(e => e.CreatedDateTime).HasColumnType("datetime");
            entity.Property(e => e.Dbase).HasMaxLength(255);
            entity.Property(e => e.District).HasMaxLength(255);
            entity.Property(e => e.Dmanager)
                .HasMaxLength(255)
                .HasColumnName("DManager");
            entity.Property(e => e.Email).HasMaxLength(255);
            entity.Property(e => e.Fmanager)
                .HasMaxLength(255)
                .HasColumnName("FManager");
            entity.Property(e => e.Franchise).HasMaxLength(50);
            entity.Property(e => e.FranchiseTmt).HasColumnName("FranchiseTMT");
            entity.Property(e => e.Inventlocation).HasMaxLength(255);
            entity.Property(e => e.Name).HasMaxLength(255);
            entity.Property(e => e.Password).HasMaxLength(255);
            entity.Property(e => e.PriceCategory).HasMaxLength(255);
            entity.Property(e => e.RmsstoNumber)
                .HasMaxLength(255)
                .HasColumnName("RMSstoNumber");
            entity.Property(e => e.Server).HasMaxLength(255);
            entity.Property(e => e.StartDate).HasMaxLength(50);
            entity.Property(e => e.StoreIdcloud).HasMaxLength(100);
            entity.Property(e => e.Storenumber)
                .HasMaxLength(255)
                .HasColumnName("storenumber");
            entity.Property(e => e.SyncVersion).HasDefaultValue(1L);
            entity.Property(e => e.TempCloudId).HasMaxLength(50);
            entity.Property(e => e.UpdatedDateTime).HasColumnType("datetime");
            entity.Property(e => e.Username).HasMaxLength(255);
            entity.Property(e => e.Zkip)
                .HasMaxLength(255)
                .HasColumnName("ZKIP");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Users__3214EC273689BB1B");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.CreatedDateTime).HasColumnType("datetime");
            entity.Property(e => e.Department).HasMaxLength(100);
            entity.Property(e => e.Email).HasMaxLength(255);
            entity.Property(e => e.Password).HasMaxLength(100);
            entity.Property(e => e.Role).HasMaxLength(100);
            entity.Property(e => e.UpdatedDateTime).HasColumnType("datetime");
            entity.Property(e => e.User1)
                .HasMaxLength(100)
                .HasColumnName("User");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
