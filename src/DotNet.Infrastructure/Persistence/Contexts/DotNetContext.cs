using Microsoft.EntityFrameworkCore;
using DotNet.ApplicationCore.Entities;
using DotNet.ApplicationCore.Entities.AdministrativeUnit;
using System;
using static DotNet.ApplicationCore.Utils.Enums.GlobalEnum;
using DotNet.ApplicationCore.DTOs.VM;
using DotNet.ApplicationCore.DTOs;

namespace DotNet.Infrastructure.Persistence.Contexts
{
    public class DotNetContext : DbContext
    {
        public DotNetContext(DbContextOptions<DotNetContext> options) : base(options)
        {
            //Database. SetInitializer<DotNetContext>(null);
        }

        public DbSet<Users> Users { get; set; }
        public DbSet<Permission> Permissions { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<UserRole> UserRoles { get; set; }
        public DbSet<GlobalSetting> GlobalSettings { get; set; }
        public DbSet<NotificationArea> NotificationAreas { get; set; }
        public DbSet<SMSNotification> SMSNotifications { get; set; }
        public DbSet<PermissionUserRoleMap> PermissionUserRoleMaps { get; set; }
        public DbSet<Country> Countrys { get; set; }
        public DbSet<CountryDivisionMap> CountryDivisionMaps { get; set; }
        public DbSet<Division> Divisions { get; set; }
        public DbSet<DivisionDistrictMap> DivisionDistrictMaps { get; set; }
        public DbSet<District> Districts { get; set; }
        public DbSet<DistrictUpazilaCityCorporationMap> DistrictUpazilaCityCorporationMaps { get; set; }
        public DbSet<UpazilaCityCorporation> UpazilaCityCorporations { get; set; }
        public DbSet<UpazilaCityCorporationThanaMap> UpazilaCityCorporationThanaMaps { get; set; }
        public DbSet<Thana> Thanas { get; set; }
        public DbSet<Mouza> Mouzas { get; set; }
        public DbSet<ThanaUnionWardMap> ThanaUnionWardMaps { get; set; }
        public DbSet<UnionWard> UnionWards { get; set; }
        public DbSet<UnionWardVillageAreaMap> UnionWardVillageAreaMaps { get; set; }
        public DbSet<VillageArea> VillageAreas { get; set; }
        public DbSet<VillageAreaParaMap> VillageAreaParaMaps { get; set; }
        public DbSet<Organization> Organizations { get; set; }
        public DbSet<OrganizationCountryMap> OrganizationCountryMaps { get; set; }
        public DbSet<OrganizationDivisionMap> OrganizationDivisionMaps { get; set; }
        public DbSet<OrganizationDistrictMap> OrganizationDistrictMaps { get; set; }
        public DbSet<OrganizationUpazilaCityCorporationMap> OrganizationUpazilaCityCorporationMaps { get; set; }
        public DbSet<OrganizationThanaMap> OrganizationThanaMaps { get; set; }
        public DbSet<OrganizationUnionWardMap> OrganizationUnionWardMaps { get; set; }
        public DbSet<OrganizationVillageAreaMap> OrganizationVillageAreaMaps { get; set; }
        public DbSet<OrganizationParaMap> OrganizationParaMaps { get; set; }
        public DbSet<Designation> Designations { get; set; }
        public DbSet<Attachments> Attachments { get; set; }
        public DbSet<RoleType> RolesTypes { get; set; }

        public DbSet<City> Citys { get; set; }

        public DbSet<VMDashboard> DashboardSummaries { get; set; }
        public DbSet<AV> AVs { get; set; }
        public DbSet<Complain> Complains { get; set; }
        public DbSet<ComplainCategory> ComplainCategorys { get; set; }
        public DbSet<ApplicationStatus> ApplicationStatuss { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<VMDashboard>().HasNoKey();
            modelBuilder.Entity<VMDashboardChart>().HasNoKey();
            modelBuilder.Entity<VMAgentAttendance>().HasNoKey();
            
        }

    }
}