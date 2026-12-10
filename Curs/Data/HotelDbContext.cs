using System.Data.Entity;
using Curs.Models;

namespace Curs.Data
{
    public class HotelDbContext : DbContext
    {
        public HotelDbContext() : base("name=HotelDbConnection")
        {
            Database.SetInitializer<HotelDbContext>(null);
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Guest> Guests { get; set; }
        public DbSet<Admin> Admins { get; set; }
        public DbSet<Receptionist> Receptionists { get; set; }

        public DbSet<RoomType> RoomTypes { get; set; }
        public DbSet<Room> Rooms { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<AddService> AddServices { get; set; }
        public DbSet<ServicesDetails> ServiceDetails { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.HasDefaultSchema("public");

            // users
            modelBuilder.Entity<User>().ToTable("users");
            modelBuilder.Entity<User>().Property(u => u.Id).HasColumnName("id");
            modelBuilder.Entity<User>().Property(u => u.Login).HasColumnName("login");
            modelBuilder.Entity<User>().Property(u => u.Password).HasColumnName("password");
            modelBuilder.Entity<User>().Property(u => u.FullName).HasColumnName("full_name");
            modelBuilder.Entity<User>().Property(u => u.Phone).HasColumnName("phone");

            //guests: отдельная таблица со своим id, не наследник users
            modelBuilder.Entity<Guest>().ToTable("guests");
            modelBuilder.Entity<Guest>().HasKey(g => g.Id);
            modelBuilder.Entity<Guest>().Property(g => g.Id).HasColumnName("id");
            modelBuilder.Entity<Guest>().Property(g => g.FullName).HasColumnName("full_name");
            modelBuilder.Entity<Guest>().Property(g => g.Phone).HasColumnName("phone");
            modelBuilder.Entity<Guest>().Property(g => g.UserId).HasColumnName("user_id");

            // admins (TPT - в БД ключ называется user_id)
            modelBuilder.Entity<Admin>().ToTable("admins");
            modelBuilder.Entity<Admin>().Property(a => a.Id).HasColumnName("user_id");
            modelBuilder.Entity<Admin>().Property(a => a.AccessLevel).HasColumnName("access_level");

            // receptionists (TPT - в БД ключ называется user_id)
            modelBuilder.Entity<Receptionist>().ToTable("receptionists");
            modelBuilder.Entity<Receptionist>().Property(r => r.Id).HasColumnName("user_id");
            modelBuilder.Entity<Receptionist>().Property(r => r.EmployeeId).HasColumnName("employee_id");

            // room_types
            modelBuilder.Entity<RoomType>().ToTable("room_types");
            modelBuilder.Entity<RoomType>().Property(rt => rt.Id).HasColumnName("id");
            modelBuilder.Entity<RoomType>().Property(rt => rt.Name).HasColumnName("name");
            modelBuilder.Entity<RoomType>().Property(rt => rt.PricePerNight).HasColumnName("price_per_night");
            modelBuilder.Entity<RoomType>().Property(rt => rt.Capacity).HasColumnName("capacity");
            modelBuilder.Entity<RoomType>().Property(rt => rt.Description).HasColumnName("description");

            // rooms
            modelBuilder.Entity<Room>().ToTable("rooms");
            modelBuilder.Entity<Room>().Property(r => r.Id).HasColumnName("id");
            modelBuilder.Entity<Room>().Property(r => r.Floor).HasColumnName("floor");
            modelBuilder.Entity<Room>().Property(r => r.Number).HasColumnName("number");
            modelBuilder.Entity<Room>().Ignore(r => r.Status);
            modelBuilder.Entity<Room>().Property(r => r.StatusText).HasColumnName("status");
            modelBuilder.Entity<Room>().Property(r => r.RoomTypeId).HasColumnName("room_type_id");

            // bookings
            modelBuilder.Entity<Booking>().ToTable("bookings");
            modelBuilder.Entity<Booking>().Property(b => b.Id).HasColumnName("id");
            modelBuilder.Entity<Booking>().Property(b => b.GuestId).HasColumnName("guest_id");
            modelBuilder.Entity<Booking>().Property(b => b.RoomId).HasColumnName("room_id");
            modelBuilder.Entity<Booking>().Property(b => b.CheckInDate).HasColumnName("check_in_date");
            modelBuilder.Entity<Booking>().Property(b => b.CheckOutDate).HasColumnName("check_out_date");
            modelBuilder.Entity<Booking>().Ignore(b => b.BookingStatus);
            modelBuilder.Entity<Booking>().Property(b => b.BookingStatusText).HasColumnName("booking_status");
            modelBuilder.Entity<Booking>().Property(b => b.TotalPrice).HasColumnName("total_price");

            // add_services
            modelBuilder.Entity<AddService>().ToTable("add_services");
            modelBuilder.Entity<AddService>().Property(s => s.Id).HasColumnName("id");
            modelBuilder.Entity<AddService>().Property(s => s.Name).HasColumnName("name");
            modelBuilder.Entity<AddService>().Property(s => s.Description).HasColumnName("description");
            modelBuilder.Entity<AddService>().Property(s => s.PricePerDay).HasColumnName("price_per_day");

            // services_details
            modelBuilder.Entity<ServicesDetails>().ToTable("services_details");
            //в БД составной ключ, столбца id нет
            modelBuilder.Entity<ServicesDetails>().HasKey(sd => new { sd.BookingId, sd.AddServiceId, sd.DateProvided });
            modelBuilder.Entity<ServicesDetails>().Property(sd => sd.BookingId).HasColumnName("booking_id");
            modelBuilder.Entity<ServicesDetails>().Property(sd => sd.AddServiceId).HasColumnName("add_service_id");
            modelBuilder.Entity<ServicesDetails>().Property(sd => sd.Quantity).HasColumnName("quantity");
            modelBuilder.Entity<ServicesDetails>().Property(sd => sd.PriceAtBooking).HasColumnName("price_at_booking");
            modelBuilder.Entity<ServicesDetails>().Property(sd => sd.DateProvided).HasColumnName("date_provided");

            // Связи
            modelBuilder.Entity<Room>()
                .HasRequired(r => r.RoomType)
                .WithMany(rt => rt.Rooms)
                .HasForeignKey(r => r.RoomTypeId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Booking>()
                .HasRequired(b => b.Guest)
                .WithMany()
                .HasForeignKey(b => b.GuestId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Booking>()
                .HasRequired(b => b.Room)
                .WithMany()
                .HasForeignKey(b => b.RoomId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<ServicesDetails>()
                .HasRequired(sd => sd.Booking)
                .WithMany(b => b.ServiceDetails)
                .HasForeignKey(sd => sd.BookingId)
                .WillCascadeOnDelete(true);

            modelBuilder.Entity<ServicesDetails>()
                .HasRequired(sd => sd.AddService)
                .WithMany()
                .HasForeignKey(sd => sd.AddServiceId)
                .WillCascadeOnDelete(false);

            base.OnModelCreating(modelBuilder);
        }
    }
}