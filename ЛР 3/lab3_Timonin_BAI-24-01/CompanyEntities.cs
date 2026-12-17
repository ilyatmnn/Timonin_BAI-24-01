using System;
using System.Data.Entity;
using WpfApp.Model;

namespace WpfApp
{
    public class CompanyEntities : DbContext
    {
        static CompanyEntities()
        {
            Database.SetInitializer(new CompanyInitializer());
        }

        public CompanyEntities() : base("name=CompanyEntities") { }

        public DbSet<Role> Roles { get; set; }
        public DbSet<Person> Persons { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Role>().ToTable("Role");
            modelBuilder.Entity<Person>().ToTable("People");
            modelBuilder.Entity<Person>().HasRequired(person => person.Role)
                .WithMany(role => role.Persons).HasForeignKey(person => person.RoleId)
                .WillCascadeOnDelete(false);
        }
    }

    internal class CompanyInitializer : CreateDatabaseIfNotExists<CompanyEntities>
    {
        protected override void Seed(CompanyEntities context)
        {
            var role0 = context.Roles.Add(new Role { NameRole = "Не задано" });
            var role1 = context.Roles.Add(new Role { NameRole = "Руководитель" });
            var role2 = context.Roles.Add(new Role { NameRole = "Инженер" });
            var role3 = context.Roles.Add(new Role { NameRole = "Программист" });
            context.Persons.Add(new Person { Role = role1, FirstName = "Алексей", LastName = "Смирнов", Birthday = new DateTime(1985, 6, 14) });
            context.Persons.Add(new Person { Role = role2, FirstName = "Марина", LastName = "Кузнецова", Birthday = new DateTime(1990, 11, 3) });
            context.Persons.Add(new Person { Role = role3, FirstName = "Дмитрий", LastName = "Орлов", Birthday = new DateTime(1994, 1, 27) });
            context.Persons.Add(new Person { Role = role3, FirstName = "Ольга", LastName = "Белова", Birthday = new DateTime(1996, 8, 19) });
            context.SaveChanges();
        }
    }
}