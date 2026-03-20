using EventMasterService.core.Entities;
using EventMasterService.Core.Entities;
using Microsoft.EntityFrameworkCore;
using System;

namespace EventMasterService.Infrastructure
{
    public class DBContext : DbContext
    {
        public DBContext(DbContextOptions<DBContext> options) : base(options) { }

        public DbSet<rights> rights { get; set; }
        public DbSet<usermaster> usermaster { get; set; }
        public DbSet<usergroupmaster> usergroupmaster { get; set; }
        public DbSet<citymaster> citymaster { get; set; }
        public DbSet<countrymaster> countrymaster { get; set; }
        public DbSet<lookupmaster> lookupmaster { get; set; }
        public DbSet<statemaster> statemaster { get; set; }
        public DbSet<usergrouprights> usergrouprights { get; set; }
        public DbSet<userinfo> userinfo { get; set; }
        public DbSet<eventmaster> eventmaster { get; set; }
        public DbSet<eventtype> eventtype { get; set; }
        public DbSet<eventcategory> eventcategory { get; set; }
        public DbSet<inventorymaster> inventorymaster { get; set; }
        public DbSet<clientmaster> clientmaster { get; set; }
        public DbSet<hallmaster> hallmaster { get; set; }
        public DbSet<agencymaster> agencymaster { get; set; }
        public DbSet<zonemanagermaster> zonemanagermaster { get; set; }
        public DbSet<eventhalldtl> eventhalldtl { get; set; }
        public DbSet<eventinvdtl> eventinvdtl { get; set; }
        public DbSet<sectionmaster> sectionmaster { get; set; }
        public DbSet<stallarea> stallarea { get; set; }
        public DbSet<spacetype> spacetype { get; set; }
        public DbSet<stallmaster> stallmaster { get; set; }
        public DbSet<stallbooking> stallbooking { get; set; }
        public DbSet<receiptentry> receiptentry { get; set; }
        public DbSet<clientcategory> clientcategory { get; set; }
        public DbSet<mstcategory> mstcategory { get; set; }
        public DbSet<mstbusinesscategory> mstbusinesscategory { get; set; }
        public DbSet<mstbusinesstype> mstbusinesstype { get; set; }
        public DbSet<mstservicetype> mstservicetype { get; set; }

    }
}
