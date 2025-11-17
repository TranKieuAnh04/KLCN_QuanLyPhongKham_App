//using System;
//using System.Collections.Generic;
//using Microsoft.EntityFrameworkCore;
//using PhongKhamAPI.Dtos;
//using PhongKhamAPI.Models;

//namespace PhongKhamAPI.Data;

//public partial class DA_QL_PHONGKHAM_FULLContext : DbContext
//{
//    public DA_QL_PHONGKHAM_FULLContext()
//    {
//    }

//    public DA_QL_PHONGKHAM_FULLContext(DbContextOptions<DA_QL_PHONGKHAM_FULLContext> options)
//        : base(options)
//    {
//    }

//    public virtual DbSet<Bacsi> Bacsis { get; set; }

//    public virtual DbSet<Bangphancong> Bangphancongs { get; set; }

//    public virtual DbSet<Benhnhan> Benhnhans { get; set; }

//    public virtual DbSet<ChitietLichkham> ChitietLichkhams { get; set; }

//    public virtual DbSet<Chitietcd> Chitietcds { get; set; }

//    public virtual DbSet<Chitiettoathuoc> Chitiettoathuocs { get; set; }

//    public virtual DbSet<CtDichvu> CtDichvus { get; set; }

//    public virtual DbSet<Danhmucdichvu> Danhmucdichvus { get; set; }

//    public virtual DbSet<Danhmucthuoc> Danhmucthuocs { get; set; }

//    public virtual DbSet<DongiaDichvu> DongiaDichvus { get; set; }

//    public virtual DbSet<DongiaThuoc> DongiaThuocs { get; set; }

//    public virtual DbSet<Donvi> Donvis { get; set; }

//    public virtual DbSet<Hoadon> Hoadons { get; set; }

//    public virtual DbSet<Loainhanvien> Loainhanviens { get; set; }

//    public virtual DbSet<Mucbhyt> Mucbhyts { get; set; }

//    public virtual DbSet<Mucphitiepnhan> Mucphitiepnhans { get; set; }

//    public virtual DbSet<Nhanvien> Nhanviens { get; set; }

//    public virtual DbSet<Phieuchidinh> Phieuchidinhs { get; set; }

//    public virtual DbSet<Phieuhenlichkham> Phieuhenlichkhams { get; set; }

//    public virtual DbSet<Phieukhambenh> Phieukhambenhs { get; set; }

//    public virtual DbSet<Phongkham> Phongkhams { get; set; }

//    public virtual DbSet<Quyen> Quyens { get; set; }

//    public virtual DbSet<Taikhoan> Taikhoans { get; set; }

//    public virtual DbSet<Toathuoc> Toathuocs { get; set; }

//    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
//#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
//        => optionsBuilder.UseSqlServer("Server=LAPTOP-6HM64GGF\\SQLEXPRESS;Database=DA_QL_PHONGKHAM_FULL;User Id=sa;Password=123;TrustServerCertificate=True;MultipleActiveResultSets=True;");

//    protected override void OnModelCreating(ModelBuilder modelBuilder)
//    {
//        base.OnModelCreating(modelBuilder);
//        modelBuilder.Entity<Bacsi>(entity =>
//        {
//            entity.HasKey(e => e.Mabs).HasName("PK__BACSI__603FFF981EA35846");

//            entity.HasOne(d => d.MadonviNavigation).WithMany(p => p.Bacsis).HasConstraintName("FK__BACSI__MADONVI__239E4DCF");

//            entity.HasOne(d => d.MaquyenNavigation).WithMany(p => p.Bacsis).HasConstraintName("FK__BACSI__MAQUYEN__21B6055D");

//            entity.HasOne(d => d.MatruongkhoaNavigation).WithMany(p => p.InverseMatruongkhoaNavigation).HasConstraintName("FK__BACSI__MATRUONGK__22AA2996");
//        });

//        modelBuilder.Entity<Bangphancong>(entity =>
//        {
//            entity.HasKey(e => e.Mapc).HasName("PK__BANGPHAN__603F61C3306134A5");

//            entity.HasOne(d => d.MabsNavigation).WithMany(p => p.Bangphancongs).HasConstraintName("FK__BANGPHANCO__MABS__75A278F5");

//            entity.HasOne(d => d.ManvNavigation).WithMany(p => p.Bangphancongs).HasConstraintName("FK__BANGPHANCO__MANV__74AE54BC");
//        });

//        modelBuilder.Entity<Benhnhan>(entity =>
//        {
//            entity.HasKey(e => e.Mabn).HasName("PK__BENHNHAN__603FFF9FFA94F18A");
//        });

//        modelBuilder.Entity<ChitietLichkham>(entity =>
//        {
//            entity.HasKey(e => e.Maptn).HasName("PK__CHITIET___7B35DAB72850264B");

//            entity.Property(e => e.Trangthai).HasDefaultValue("Chưa thanh toán");

//            entity.HasOne(d => d.MabnNavigation).WithMany(p => p.ChitietLichkhams).HasConstraintName("FK__CHITIET_LI__MABN__49C3F6B7");

//            entity.HasOne(d => d.ManvNavigation).WithMany(p => p.ChitietLichkhams).HasConstraintName("FK__CHITIET_LI__MANV__4BAC3F29");

//            entity.HasOne(d => d.MaphongNavigation).WithMany(p => p.ChitietLichkhams).HasConstraintName("FK__CHITIET_L__MAPHO__4AB81AF0");
//        });

//        //modelBuilder.Entity<Chitietcd>(entity =>
//        //{
//        //    entity.HasKey(e => new { e.Mapcd, e.Madv }).HasName("PK_CTDONDV");

//        //    entity.HasOne(d => d.MadvNavigation).WithMany(p => p.Chitietcds)
//        //        .OnDelete(DeleteBehavior.ClientSetNull)
//        //        .HasConstraintName("FK__CHITIETCD__MADV__628FA481");

//        //    entity.HasOne(d => d.MapcdNavigation).WithMany(p => p.Chitietcds)
//        //        .OnDelete(DeleteBehavior.ClientSetNull)
//        //        .HasConstraintName("FK__CHITIETCD__MAPCD__619B8048");
//        //});
//        modelBuilder.Entity<Chitietcd>(entity =>
//        {
//            entity.HasKey(e => new { e.Mapcd, e.Madv, e.Mactdv }).HasName("PK_CTDONDV");

//            entity.HasOne(d => d.MadvNavigation).WithMany(p => p.Chitietcds)
//                .OnDelete(DeleteBehavior.ClientSetNull);

//            entity.HasOne(d => d.MapcdNavigation).WithMany(p => p.Chitietcds)
//                .OnDelete(DeleteBehavior.ClientSetNull);

//            entity.HasOne(d => d.MactdvNavigation).WithMany(p => p.Chitietcds)
//                .OnDelete(DeleteBehavior.ClientSetNull);
//        });


//        modelBuilder.Entity<Chitiettoathuoc>(entity =>
//        {
//            entity.HasKey(e => new { e.Matt, e.Mathuoc }).HasName("PK_CT_TOATHUOC");

//            entity.HasOne(d => d.MathuocNavigation).WithMany(p => p.Chitiettoathuocs)
//                .OnDelete(DeleteBehavior.ClientSetNull)
//                .HasConstraintName("FK__CHITIETTO__MATHU__59063A47");

//            entity.HasOne(d => d.MattNavigation).WithMany(p => p.Chitiettoathuocs)
//                .OnDelete(DeleteBehavior.ClientSetNull)
//                .HasConstraintName("FK__CHITIETTOA__MATT__5812160E");
//        });

//        modelBuilder.Entity<CtDichvu>(entity =>
//        {
//            entity.HasKey(e => e.Mactdv).HasName("PK__CT_DICHV__F50D5550D36726C7");

//            entity.HasOne(d => d.MadvNavigation).WithMany(p => p.CtDichvus).HasConstraintName("FK__CT_DICHVU__MADV__4222D4EF");

//            entity.HasOne(d => d.MaphongNavigation).WithMany(p => p.CtDichvus).HasConstraintName("FK__CT_DICHVU__MAPHO__4316F928");
//        });

//        modelBuilder.Entity<Danhmucdichvu>(entity =>
//        {
//            entity.HasKey(e => e.Madv).HasName("PK__DANHMUCD__603F0055070C702E");
//        });

//        modelBuilder.Entity<Danhmucthuoc>(entity =>
//        {
//            entity.HasKey(e => e.Mathuoc).HasName("PK__DANHMUCT__3C35A2513911FB1B");
//        });

//        modelBuilder.Entity<DongiaDichvu>(entity =>
//        {
//            entity.HasKey(e => new { e.Madv, e.Ngcapnhat }).HasName("PK_DONGIA_DV");

//            entity.HasOne(d => d.MadvNavigation).WithMany(p => p.DongiaDichvus)
//                .OnDelete(DeleteBehavior.ClientSetNull)
//                .HasConstraintName("FK__DONGIA_DIC__MADV__3F466844");
//        });

//        modelBuilder.Entity<DongiaThuoc>(entity =>
//        {
//            entity.HasOne(d => d.MathuocNavigation).WithMany(p => p.DongiaThuocs)
//                .OnDelete(DeleteBehavior.ClientSetNull)
//                .HasConstraintName("FK__DONGIA_TH__MATHU__3A81B327");
//        });

//        modelBuilder.Entity<Donvi>(entity =>
//        {
//            entity.HasKey(e => e.Madonvi).HasName("PK__DONVI__76A581AD1C877C88");

//            entity.HasMany(d => d.Maphongs).WithMany(p => p.Madonvis)
//                .UsingEntity<Dictionary<string, object>>(
//                    "DonviPhong",
//                    r => r.HasOne<Phongkham>().WithMany()
//                        .HasForeignKey("Maphong")
//                        .OnDelete(DeleteBehavior.ClientSetNull)
//                        .HasConstraintName("FK__DONVI_PHO__MAPHO__173876EA"),
//                    l => l.HasOne<Donvi>().WithMany()
//                        .HasForeignKey("Madonvi")
//                        .OnDelete(DeleteBehavior.ClientSetNull)
//                        .HasConstraintName("FK__DONVI_PHO__MADON__164452B1"),
//                    j =>
//                    {
//                        j.HasKey("Madonvi", "Maphong").HasName("PK__DONVI_PH__4A429A88CA02F8D4");
//                        j.ToTable("DONVI_PHONG");
//                        j.IndexerProperty<string>("Madonvi")
//                            .HasMaxLength(20)
//                            .IsUnicode(false)
//                            .HasColumnName("MADONVI");
//                        j.IndexerProperty<string>("Maphong")
//                            .HasMaxLength(20)
//                            .IsUnicode(false)
//                            .HasColumnName("MAPHONG");
//                    });
//        });

//        modelBuilder.Entity<Hoadon>(entity =>
//        {
//            entity.HasKey(e => e.Mahd).HasName("PK__HOADON__603F20CE024DA4EB");

//            entity.HasOne(d => d.MabnNavigation).WithMany(p => p.Hoadons).HasConstraintName("FK__HOADON__MABN__656C112C");

//            entity.HasOne(d => d.ManvNavigation).WithMany(p => p.Hoadons).HasConstraintName("FK__HOADON__MANV__66603565");

//            entity.HasOne(d => d.MapcdNavigation).WithMany(p => p.Hoadons).HasConstraintName("FK__HOADON__MAPCD__68487DD7");

//            entity.HasOne(d => d.MaptnNavigation).WithMany(p => p.Hoadons).HasConstraintName("FK__HOADON__MAPTN__6754599E");

//            entity.HasOne(d => d.MattNavigation).WithMany(p => p.Hoadons).HasConstraintName("FK__HOADON__MATT__693CA210");
//        });

//        modelBuilder.Entity<Loainhanvien>(entity =>
//        {
//            entity.HasKey(e => e.Maloainv).HasName("PK__LOAINHAN__AFCB36C651071005");
//        });

//        modelBuilder.Entity<Mucbhyt>(entity =>
//        {
//            entity.HasKey(e => e.Mamuc).HasName("PK__MUCBHYT__7B73B856BF63CEDE");
//        });

//        modelBuilder.Entity<Mucphitiepnhan>(entity =>
//        {
//            entity.HasKey(e => e.Mamuc).HasName("PK__MUCPHITI__7B73B856BB698169");
//        });

//        modelBuilder.Entity<Nhanvien>(entity =>
//        {
//            entity.HasKey(e => e.Manv).HasName("PK__NHANVIEN__603F5114ADC762C4");

//            entity.HasOne(d => d.MadonviNavigation).WithMany(p => p.Nhanviens).HasConstraintName("FK__NHANVIEN__MADONV__300424B4");

//            entity.HasOne(d => d.MaloainvNavigation).WithMany(p => p.Nhanviens).HasConstraintName("FK__NHANVIEN__MALOAI__2F10007B");

//            entity.HasOne(d => d.ManvqlNavigation).WithMany(p => p.InverseManvqlNavigation).HasConstraintName("FK__NHANVIEN__MANVQL__2E1BDC42");

//            entity.HasOne(d => d.MaquyenNavigation).WithMany(p => p.Nhanviens).HasConstraintName("FK__NHANVIEN__MAQUYE__2D27B809");
//        });

//        modelBuilder.Entity<Phieuchidinh>(entity =>
//        {
//            entity.HasKey(e => e.Mapcd).HasName("PK__PHIEUCHI__7B35413736128C6F");

//            entity.Property(e => e.Trangthai).HasDefaultValue("Chưa thanh toán");

//            entity.HasOne(d => d.MapkNavigation).WithOne(p => p.Phieuchidinh).HasConstraintName("FK__PHIEUCHIDI__MAPK__5EBF139D");
//        });

//        modelBuilder.Entity<Phieuhenlichkham>(entity =>
//        {
//            entity.HasKey(e => e.Madk).HasName("PK__PHIEUHEN__603F0042E82EABFF");

//            entity.Property(e => e.Ngaygiodk).HasDefaultValueSql("(getdate())");
//            entity.Property(e => e.Ngaygiokham).HasDefaultValueSql("(getdate())");
//            entity.Property(e => e.Trangthai).HasDefaultValue("Chưa tiếp nhận");

//            entity.HasOne(d => d.MabnNavigation).WithMany(p => p.Phieuhenlichkhams).HasConstraintName("FK__PHIEUHENLI__MABN__6FE99F9F");

//            entity.HasOne(d => d.MabsNavigation).WithMany(p => p.Phieuhenlichkhams).HasConstraintName("FK__PHIEUHENLI__MABS__70DDC3D8");

//            entity.HasOne(d => d.MadonviNavigation).WithMany(p => p.Phieuhenlichkhams).HasConstraintName("FK__PHIEUHENL__MADON__71D1E811");
//        });

//        modelBuilder.Entity<Phieukhambenh>(entity =>
//        {
//            entity.HasKey(e => e.Mapk).HasName("PK__PHIEUKHA__603F61CB8A14DD8B");

//            entity.HasOne(d => d.MabnNavigation).WithMany(p => p.Phieukhambenhs).HasConstraintName("FK__PHIEUKHAMB__MABN__4E88ABD4");

//            entity.HasOne(d => d.MabsNavigation).WithMany(p => p.Phieukhambenhs).HasConstraintName("FK__PHIEUKHAMB__MABS__4F7CD00D");
//        });

//        modelBuilder.Entity<Phongkham>(entity =>
//        {
//            entity.HasKey(e => e.Maphong).HasName("PK__PHONGKHA__CE71B252ABA14935");
//        });

//        modelBuilder.Entity<Quyen>(entity =>
//        {
//            entity.HasKey(e => e.Maquyen).HasName("PK__QUYEN__F2A840CF8BADD19C");
//        });

//        modelBuilder.Entity<Taikhoan>(entity =>
//        {
//            entity.HasKey(e => e.Matk).HasName("PK__TAIKHOAN__602372166ACB12DD");

//            entity.Property(e => e.Ngaytao).HasDefaultValueSql("(getdate())");

//            entity.HasOne(d => d.MabsNavigation).WithMany(p => p.Taikhoans).HasConstraintName("FK_TK_BACSI");

//            entity.HasOne(d => d.ManvNavigation).WithMany(p => p.Taikhoans).HasConstraintName("FK_TK_NHANVIEN");

//            entity.HasOne(d => d.MaquyenNavigation).WithMany(p => p.Taikhoans)
//                .OnDelete(DeleteBehavior.ClientSetNull)
//                .HasConstraintName("FK_TK_QUYEN");
//        });

//        modelBuilder.Entity<Toathuoc>(entity =>
//        {
//            entity.HasKey(e => e.Matt).HasName("PK__TOATHUOC__6023720FBDC44C75");

//            entity.Property(e => e.Trangthai).HasDefaultValue("Chưa thanh toán");

//            entity.HasOne(d => d.MapkNavigation).WithOne(p => p.Toathuoc).HasConstraintName("FK__TOATHUOC__MAPK__5535A963");
//        });

//        OnModelCreatingPartial(modelBuilder);
//        modelBuilder.Entity<PhongTheoDonViDto>().HasNoKey();
//    }

//    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
//}
