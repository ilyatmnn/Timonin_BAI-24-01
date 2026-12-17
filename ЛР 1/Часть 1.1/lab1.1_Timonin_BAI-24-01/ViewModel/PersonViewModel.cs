using System;
using System.Collections.ObjectModel;
using WpfApp.Model;

namespace WpfApp.ViewModel
{
    public class PersonViewModel
    {
        public ObservableCollection<Person> ListPerson { get; set; } = new ObservableCollection<Person>();

        public PersonViewModel()
        {
            this.ListPerson.Add(new Person
            {
                Id = 1,
                RoleId = 1,
                FirstName = "Алексей",
                LastName = "Смирнов",
                Birthday = new DateTime(1985, 06, 14)
            });
            this.ListPerson.Add(new Person
            {
                Id = 2,
                RoleId = 2,
                FirstName = "Марина",
                LastName = "Кузнецова",
                Birthday = new DateTime(1990, 11, 03)
            });
            this.ListPerson.Add(new Person
            {
                Id = 3,
                RoleId = 3,
                FirstName = "Дмитрий",
                LastName = "Орлов",
                Birthday = new DateTime(1994, 01, 27)
            });
            this.ListPerson.Add(new Person
            {
                Id = 4,
                RoleId = 3,
                FirstName = "Ольга",
                LastName = "Белова",
                Birthday = new DateTime(1996, 08, 19)
            });
        }
    }
}
