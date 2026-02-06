using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using mapp.Entities;
using mapp.Entities.Enums;

namespace mapp.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<UserEntity> Usuarios { get; set; }
    public DbSet<ReferenteAfectivoEntity> Referentes { get; set; }
    public DbSet<UsmyaEntity> Usmyas { get; set; }
    public DbSet<EventEntity> Events { get; set; }
    public DbSet<EspacioEntity> Espacios { get; set; }
    public DbSet<ActividadEntity> Actividades { get; set; }
    public DbSet<AsistenciaEntity> Asistencias { get; set; }
    public DbSet<EspacioPoblacion> EspacioPoblaciones { get; set; }
    public DbSet<ReferenteUsmyaEntity> ReferenteUsmyas { get; set; }
    public DbSet<EfectorUsmyaEntity> EfectorUsmyas { get; set; }
    public DbSet<NotaTrayectoriaEntity> NotasTrayectoria { get; set; }
    public DbSet<ChatEntity> Chats { get; set; }
    public DbSet<IntegranteChatEntity> IntegrantesChat { get; set; }
    public DbSet<MensajeEntity> Mensajes { get; set; }

    private static UserRoleEnum ConvertStringToRole(string roleString)
    {
        return UserRoleHelper.TryParseRole(roleString, out var role) ? role : UserRoleEnum.DefaultUser;
    }

    private static TipoOrganizacionEnum ConvertStringToTipoOrganizacion(string tipoString)
    {
        TipoOrganizacionHelper.TryParseTipoOrganizacion(tipoString, out var tipo);
        return tipo;
    }

    private static PoblacionVinculadaEnum ConvertStringToPoblacion(string poblacionString)
    {
        PoblacionVinculadaHelper.TryParsePoblacion(poblacionString, out var poblacion);
        return poblacion;
    }

    private static EstadoAsistenciaEnum ConvertStringToEstado(string estadoString)
    {
        EstadoAsistenciaHelper.TryParseEstado(estadoString, out var estado);
        return estado;
    }

    private static ChatTipoEnum ConvertStringToChatTipo(string tipoString)
    {
        ChatTipoHelper.TryParseTipo(tipoString, out var tipo);
        return tipo;
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        // Configure UserEntity
        modelBuilder.Entity<UserEntity>(entity =>
        {
            entity.Property(e => e.Email)
                .HasMaxLength(255)
                .IsRequired();
            
            entity.HasIndex(e => e.Email).IsUnique();

            // Configurar conversión de enum a string en BD
            entity.Property(e => e.Role)
                .HasConversion(
                    v => v.ToRoleString(), // Enum -> String (BD)
                    v => ConvertStringToRole(v) // String (BD) -> Enum
                )
                .HasMaxLength(50)
                .IsRequired();
        });

        var approvalStatusConverter = new EnumToStringConverter<ApprovalStatusEnum>();

        modelBuilder.Entity<ReferenteAfectivoEntity>(entity =>
        {
            entity.Property(r => r.Nombre)
                .HasMaxLength(60)
                .IsRequired();

            entity.Property(r => r.Telefono)
                .HasMaxLength(20)
                .IsRequired();

            entity.Property(r => r.Estado)
                .HasConversion(approvalStatusConverter)
                .HasMaxLength(30)
                .IsRequired();

            entity.HasIndex(r => r.Nombre)
                .IsUnique();

            entity.HasOne(r => r.User)
                .WithOne()
                .HasForeignKey<ReferenteAfectivoEntity>(r => r.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<UsmyaEntity>(entity =>
        {
            entity.Property(u => u.Nombre)
                .HasMaxLength(60)
                .IsRequired();

            entity.Property(u => u.Dni)
                .HasMaxLength(15)
                .IsRequired();

            entity.HasIndex(u => u.Dni)
                .IsUnique();

            entity.Property(u => u.Telefono)
                .HasMaxLength(20)
                .IsRequired();

            entity.Property(u => u.Estado)
                .HasConversion(approvalStatusConverter)
                .HasMaxLength(30)
                .IsRequired();

            entity.HasOne(u => u.Referente)
                .WithOne(r => r.Usmya)
                .HasForeignKey<UsmyaEntity>(u => u.ReferenteId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(u => u.CreadoPorUser)
                .WithMany()
                .HasForeignKey(u => u.CreadoPorUserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Configure EspacioEntity
        modelBuilder.Entity<EspacioEntity>(entity =>
        {
            entity.Property(e => e.TipoOrganizacion)
                .HasConversion(
                    v => v.ToTipoOrganizacionString(),
                    v => ConvertStringToTipoOrganizacion(v)
                )
                .HasMaxLength(50)
                .IsRequired();

            entity.OwnsOne(e => e.Coordenadas, coord =>
            {
                coord.Property(c => c.Lat).HasColumnName("Latitud");
                coord.Property(c => c.Lng).HasColumnName("Longitud");
            });

            entity.HasMany(e => e.Actividades)
                .WithOne(a => a.Espacio)
                .HasForeignKey(a => a.EspacioId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasMany(e => e.PoblacionVinculada)
                .WithOne(p => p.Espacio)
                .HasForeignKey(p => p.EspacioId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Configure EspacioPoblacion
        modelBuilder.Entity<EspacioPoblacion>(entity =>
        {
            entity.Property(ep => ep.Poblacion)
                .HasConversion(
                    v => v.ToPoblacionString(),
                    v => ConvertStringToPoblacion(v)
                )
                .HasMaxLength(50)
                .IsRequired();

            entity.HasIndex(ep => new { ep.EspacioId, ep.Poblacion })
                .IsUnique();
        });

        // Configure ActividadEntity
        modelBuilder.Entity<ActividadEntity>(entity =>
        {
            entity.HasOne(a => a.Espacio)
                .WithMany(e => e.Actividades)
                .HasForeignKey(a => a.EspacioId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasMany(a => a.Asistencias)
                .WithOne(asist => asist.Actividad)
                .HasForeignKey(asist => asist.IdActividad)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Configure AsistenciaEntity
        modelBuilder.Entity<AsistenciaEntity>(entity =>
        {
            entity.Property(a => a.Estado)
                .HasConversion(
                    v => v.ToEstadoString(),
                    v => ConvertStringToEstado(v)
                )
                .HasMaxLength(20)
                .IsRequired();

            entity.HasOne(a => a.Actividad)
                .WithMany(ac => ac.Asistencias)
                .HasForeignKey(a => a.IdActividad)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(a => a.User)
                .WithMany()
                .HasForeignKey(a => a.IdUser)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(a => new { a.IdActividad, a.IdUser });
        });

        // Configure ReferenteUsmyaEntity
        modelBuilder.Entity<ReferenteUsmyaEntity>(entity =>
        {
            entity.HasOne(r => r.Usmya)
                .WithMany()
                .HasForeignKey(r => r.IdUsmya)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(r => r.Referente)
                .WithMany()
                .HasForeignKey(r => r.IdReferente)
                .OnDelete(DeleteBehavior.Cascade);

            // Constraint único para prevenir relaciones duplicadas
            entity.HasIndex(r => new { r.IdUsmya, r.IdReferente })
                .IsUnique();
        });

        // Configure EfectorUsmyaEntity
        modelBuilder.Entity<EfectorUsmyaEntity>(entity =>
        {
            entity.HasOne(e => e.Usmya)
                .WithMany()
                .HasForeignKey(e => e.IdUsmya)
                .OnDelete(DeleteBehavior.Cascade);

            // TODO: [PENDIENTE - Requiere EfectorEntity] Configurar relación con Efector
            // MOTIVO: Actualmente no existe la entidad EfectorEntity con su DbSet en ApplicationDbContext.
            // CUANDO IMPLEMENTAR: Después de crear EfectorEntity y agregarlo como DbSet:
            //   1. Descomentar la configuración de relación HasOne-WithMany
            //   2. Asegurar que la propiedad de navegación Efector esté descomentada en EfectorUsmyaEntity
            //   3. Generar una nueva migración para aplicar los cambios al esquema de base de datos
            // CÓDIGO A DESCOMENTAR:
            // entity.HasOne(e => e.Efector)
            //     .WithMany()
            //     .HasForeignKey(e => e.IdEfector)
            //     .OnDelete(DeleteBehavior.Cascade);

            // Constraint único para prevenir relaciones duplicadas
            entity.HasIndex(e => new { e.IdEfector, e.IdUsmya })
                .IsUnique();
        });

        // Configure NotaTrayectoriaEntity
        modelBuilder.Entity<NotaTrayectoriaEntity>(entity =>
        {
            entity.Property(n => n.Titulo)
                .HasMaxLength(200)
                .IsRequired();

            entity.Property(n => n.Observacion)
                .HasMaxLength(1000);

            // Índices para optimizar consultas frecuentes
            entity.HasIndex(n => n.IdUsmya);
            entity.HasIndex(n => n.IdActor);
            entity.HasIndex(n => n.Fecha);
        });

        // Configure ChatEntity
        modelBuilder.Entity<ChatEntity>(entity =>
        {
            // Conversión de enum a string en base de datos
            entity.Property(c => c.Tipo)
                .HasConversion(
                    v => v.ToTipoString(),
                    v => ConvertStringToChatTipo(v)
                )
                .HasMaxLength(50)
                .IsRequired();

            // Relación con Mensajes
            entity.HasMany(c => c.Mensajes)
                .WithOne(m => m.Chat)
                .HasForeignKey(m => m.ChatId)
                .OnDelete(DeleteBehavior.Restrict);

            // Relación con IntegrantesChat
            entity.HasMany(c => c.Integrantes)
                .WithOne(i => i.Chat)
                .HasForeignKey(i => i.ChatId)
                .OnDelete(DeleteBehavior.Restrict);

            // Índice único para prevenir duplicados (un chat por usmya y tipo)
            entity.HasIndex(c => new { c.IdUsmya, c.Tipo })
                .IsUnique();
        });

        // Configure IntegranteChatEntity
        modelBuilder.Entity<IntegranteChatEntity>(entity =>
        {
            // Constraint único para prevenir integrantes duplicados
            entity.HasIndex(i => new { i.ChatId, i.UserId })
                .IsUnique();

            // Relación opcional con UserEntity
            entity.HasOne(i => i.User)
                .WithMany()
                .HasForeignKey(i => i.UserId)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired(false);
        });

        // Configure MensajeEntity
        modelBuilder.Entity<MensajeEntity>(entity =>
        {
            entity.Property(m => m.Descripcion)
                .HasMaxLength(2000)
                .IsRequired();

            // Índice compuesto para ordenamiento eficiente de mensajes
            entity.HasIndex(m => new { m.ChatId, m.Fecha, m.Hora, m.Id });
        });
    }
}
