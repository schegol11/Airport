using Microsoft.EntityFrameworkCore;

namespace AirportApi.Models.Data;

public partial class UsersdbContext : DbContext
{
    public UsersdbContext(DbContextOptions<UsersdbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Commander> Commanders { get; set; }
    public virtual DbSet<Flight> Flights { get; set; }
    public virtual DbSet<Passenger> Passengers { get; set; }
    public virtual DbSet<Plane> Planes { get; set; }
    public virtual DbSet<Route> Routes { get; set; }
    public virtual DbSet<Ticket> Tickets { get; set; }
    public virtual DbSet<User> Users { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Route>(entity =>
        {
            entity.HasKey(e => e.Number).HasName("routes_pkey");
            entity.ToTable("routes");
            entity.Property(e => e.Number).ValueGeneratedNever().HasColumnName("number");
            entity.Property(e => e.DeparturePort).HasMaxLength(100).HasColumnName("departure_port");
            entity.Property(e => e.ArrivalPort).HasMaxLength(100).HasColumnName("arrival_port");
            entity.Property(e => e.Price).HasPrecision(10, 2).HasColumnName("price");
            entity.Property(e => e.Duration).HasColumnName("duration");
        });

        modelBuilder.Entity<Commander>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("commanders_pkey");
            entity.ToTable("commanders");
            entity.Property(e => e.Id).HasMaxLength(10).HasColumnName("id");
            entity.Property(e => e.Fio).HasMaxLength(150).HasColumnName("fio");
            entity.Property(e => e.Address).HasMaxLength(200).HasColumnName("address");
            entity.Property(e => e.Phone).HasMaxLength(30).HasColumnName("phone");
            entity.Property(e => e.Hours).HasColumnName("hours");
        });

        modelBuilder.Entity<Plane>(entity =>
        {
            entity.HasKey(e => e.Number).HasName("planes_pkey");
            entity.ToTable("planes");
            entity.HasIndex(e => e.CommanderId, "planes_commander_id_key").IsUnique();
            entity.Property(e => e.Number).HasMaxLength(10).HasColumnName("number");
            entity.Property(e => e.Model).HasMaxLength(50).HasColumnName("model");
            entity.Property(e => e.MadeDate).HasColumnName("made_date");
            entity.Property(e => e.ServiceLife).HasColumnName("service_life");
            entity.Property(e => e.Ready).HasColumnName("ready");
            entity.Property(e => e.CommanderId).HasMaxLength(10).HasColumnName("commander_id");

            entity.HasOne(d => d.Commander).WithOne(p => p.Plane)
                .HasForeignKey<Plane>(d => d.CommanderId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("planes_commander_id_fkey");
        });

        modelBuilder.Entity<Flight>(entity =>
        {
            entity.HasKey(e => e.Number).HasName("flights_pkey");
            entity.ToTable("flights");
            entity.HasIndex(e => e.RouteNumber, "flights_route_idx");
            entity.HasIndex(e => e.PlaneNumber, "flights_plane_idx");
            entity.HasIndex(e => e.Departure, "flights_departure_idx");
            entity.Property(e => e.Number).HasMaxLength(10).HasColumnName("number");
            entity.Property(e => e.RouteNumber).HasColumnName("route_number");
            entity.Property(e => e.PlaneNumber).HasMaxLength(10).HasColumnName("plane_number");
            entity.Property(e => e.Departure)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("departure");
            entity.Property(e => e.Cancelled).HasColumnName("cancelled");
            entity.Property(e => e.CancelReason).HasMaxLength(200).HasColumnName("cancel_reason");

            entity.HasOne(d => d.PlaneNumberNavigation).WithMany(p => p.Flights)
                .HasForeignKey(d => d.PlaneNumber)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("flights_plane_number_fkey");

            entity.HasOne(d => d.RouteNumberNavigation).WithMany(p => p.Flights)
                .HasForeignKey(d => d.RouteNumber)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("flights_route_number_fkey");
        });

        modelBuilder.Entity<Passenger>(entity =>
        {
            entity.HasKey(e => e.Passport).HasName("passengers_pkey");
            entity.ToTable("passengers");
            entity.Property(e => e.Passport).HasMaxLength(20).HasColumnName("passport");
            entity.Property(e => e.Fio).HasMaxLength(150).HasColumnName("fio");
            entity.Property(e => e.Address).HasMaxLength(200).HasColumnName("address");
            entity.Property(e => e.Phone).HasMaxLength(30).HasColumnName("phone");
        });

        modelBuilder.Entity<Ticket>(entity =>
        {
            entity.HasKey(e => new { e.FlightNumber, e.Passport }).HasName("tickets_pkey");
            entity.ToTable("tickets");
            entity.HasIndex(e => e.Passport, "tickets_passport_idx");
            entity.Property(e => e.FlightNumber).HasMaxLength(10).HasColumnName("flight_number");
            entity.Property(e => e.Passport).HasMaxLength(20).HasColumnName("passport");

            entity.HasOne(d => d.FlightNumberNavigation).WithMany(p => p.Tickets)
                .HasForeignKey(d => d.FlightNumber)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("tickets_flight_number_fkey");

            entity.HasOne(d => d.PassportNavigation).WithMany(p => p.Tickets)
                .HasForeignKey(d => d.Passport)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("tickets_passport_fkey");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Login).HasName("users_pkey");
            entity.ToTable("users");
            entity.Property(e => e.Login).HasMaxLength(50).HasColumnName("login");
            entity.Property(e => e.PasswordHash).HasMaxLength(200).HasColumnName("password_hash");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
