using System.Collections.ObjectModel;
using WpfApp.Model;

namespace WpfApp.ViewModel
{
    public class RoleViewModel
    {
        public ObservableCollection<Role> ListRole { get; set; } = new ObservableCollection<Role>();

        public RoleViewModel()
        {
            this.ListRole.Add(new Role
            {
                Id = 1,
                NameRole = "Руководитель"
            });
            this.ListRole.Add(new Role
            {
                Id = 2,
                NameRole = "Инженер"
            });
            this.ListRole.Add(new Role
            {
                Id = 3,
                NameRole = "Программист"
            });
        }
    }
}
