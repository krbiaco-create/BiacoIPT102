using UserManagement.ViewModels;
using UserManagement.Commands;
using Framework.Services;

namespace UserManagement.ViewModels
{
    public class MainViewModel : BaseViewModel
    {
        private BaseViewModel _currentView;
        public BaseViewModel CurrentView
        {
            get => _currentView;
            set
            {
                _currentView = value;
                OnPropertyChanged();
            }
        }

        public RelayCommand OpenHomeCommand { get; }
        public RelayCommand OpenAddCommand { get; }

        private readonly IUserService _service;

        public MainViewModel(IUserService service)
        {
            _service = service;

            OpenHomeCommand = new RelayCommand(_ => OpenHome());
            OpenAddCommand = new RelayCommand(_ => OpenAdd());

            OpenHome();
        }

        private void OpenHome()
        {
            CurrentView = new HomeViewModel(_service, this);
        }

        private void OpenAdd()
        {
            CurrentView = new AddUserViewModel(_service, this);
        }
    }
}
