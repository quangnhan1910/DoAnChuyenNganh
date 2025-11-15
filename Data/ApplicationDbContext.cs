using Microsoft.EntityFrameworkCore;
using QNTBus_Web.Models;
using RouteModel = QNTBus_Web.Models.Route;

namespace QNTBus_Web.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // DbSet cho tài khoản người dùng và phân quyền
        public DbSet<UserAccount> UserAccounts { get; set; }
        public DbSet<Role> Roles { get; set; }

        // DbSet cho Tuyến, Xe, Chuyến
        public DbSet<RouteModel> Routes { get; set; }
        public DbSet<Bus> Buses { get; set; }
        public DbSet<Trip> Trips { get; set; }

        // DbSet cho Tài xế
        public DbSet<Driver> Drivers { get; set; }

        // DbSet cho Bến xe
        public DbSet<BusStation> BusStations { get; set; }

        // DbSet cho Ghế xe
        public DbSet<BusSeat> BusSeats { get; set; }

        // DbSet cho Booking và BookingSeat
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<BookingSeat> BookingSeats { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            
            // Cấu hình BookingSeat để tránh cascade path conflict
            modelBuilder.Entity<BookingSeat>()
                .HasOne(bs => bs.Seat)
                .WithMany()
                .HasForeignKey(bs => bs.SeatId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
