using Microsoft.EntityFrameworkCore;

namespace DataScan.Models
{
    public class DataScanDbContext : DbContext
    {
        public DataScanDbContext(DbContextOptions<DataScanDbContext> options) : base(options) { }
        public DbSet<IncomingData> IncomingData { get; set; }
        public DbSet<IncomingDataComments> IncomingDataComments { get; set; }


    }
}
