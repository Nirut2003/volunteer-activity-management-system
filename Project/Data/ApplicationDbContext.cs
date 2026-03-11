using Microsoft.EntityFrameworkCore;
using Project.Models;
using System.Collections;
using System.Collections.Generic;

namespace Project.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<ActivityModel> Activities { get; set; }
        public DbSet<ActivityImage> ActivityImages { get; set; }
        public DbSet<ActivityManagerModel> ActivityManagers { get; set; }
        public DbSet<NewsModel> News { get; set; }
        public DbSet<NewsImage> NewsImages { get; set; }
        public DbSet<StudentModel> Students { get; set; }
        public DbSet<AttendeeModel> Attendees { get; set; }
        public DbSet<DonatorModel> Donators { get; set; }
        public DbSet<DonationModel> Donations { get; set; }
        public DbSet<DonationImageModel> DonationImages { get; set; }

        // ✅ เพิ่ม DbSet สำหรับ ActivityInfo
        public DbSet<ActivityInfoModel> ActivityInfos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<AttendeeModel>()
                .HasKey(a => new { a.ActivityId, a.StudentId });

            modelBuilder.Entity<AttendeeModel>()
                .HasOne(a => a.Activity)
                .WithMany(ac => ac.Attendees)
                .HasForeignKey(a => a.ActivityId);

            modelBuilder.Entity<AttendeeModel>()
                .HasOne(a => a.Student)
                .WithMany(s => s.Attendees)
                .HasForeignKey(a => a.StudentId);

            modelBuilder.Entity<ActivityImage>()
                .HasOne(ai => ai.Activity)
                .WithMany(a => a.ActivityImages)
                .HasForeignKey(ai => ai.ActivityId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<NewsModel>()
                .HasOne(n => n.Activity)
                .WithMany(a => a.NewsList)
                .HasForeignKey(n => n.ActivityId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<DonationModel>()
                .HasOne(d => d.Activity)
                .WithMany(a => a.ActivityDonations)
                .HasForeignKey(d => d.ActivityId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<DonationModel>()
                .HasOne(d => d.Donator)
                .WithMany(dn => dn.Donations)
                .HasForeignKey(d => d.DonatorId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<DonationImageModel>()
                .HasOne(di => di.Donation)
                .WithMany(d => d.DonationImages)
                .HasForeignKey(di => di.DonationId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ActivityModel>()
                .HasOne(a => a.ActivityManager)
                .WithMany(am => am.Activities)
                .HasForeignKey(a => a.ActivityManagerId)
                .OnDelete(DeleteBehavior.Restrict);

            // ✅ เพิ่มการตั้งค่า Relationship สำหรับ ActivityInfo
            modelBuilder.Entity<ActivityInfoModel>()
                .HasOne(ai => ai.Activity)
                .WithMany() // ถ้า ActivityModel ไม่มี Navigation Property กลับมา
                .HasForeignKey(ai => ai.ActivityId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}