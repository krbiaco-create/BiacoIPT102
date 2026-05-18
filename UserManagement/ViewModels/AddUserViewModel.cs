using System;
using System.Windows;
using UserManagement.Commands;
using Domain.Models;
using Framework.Services;

namespace UserManagement.ViewModels
{
    public class AddUserViewModel : BaseViewModel
    {
        private readonly IUserService _service;
        private readonly MainViewModel _main;

        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public int? Age { get; set; }
        public string? Role { get; set; }

        public RelayCommand SaveCommand { get; }
        public RelayCommand BackCommand { get; }

        public AddUserViewModel(IUserService service, MainViewModel main)
        {
            _service = service;
            _main = main;

            SaveCommand = new RelayCommand(_ => Save());
            BackCommand = new RelayCommand(_ => _main.OpenHomeCommand.Execute(null));
        }

        private void Save()
        {
            try
            {
                var user = new User
                {
                    FirstName = FirstName,
                    LastName  = LastName,
                    Age       = Age,
                    Role      = Role
                };

                _service.Create(user);
                _main.OpenHomeCommand.Execute(null);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Save failed: {ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
