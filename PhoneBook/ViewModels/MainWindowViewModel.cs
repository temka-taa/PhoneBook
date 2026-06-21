using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;
using PhoneBook.Services;

namespace PhoneBook.ViewModels
{
    /// <summary>ViewModel для главного окна-оболочки.</summary>
    public class MainWindowViewModel : ObservableObject
    {
        private readonly INavigationService _navigationService;

        public INavigationService NavigationService => _navigationService;

        public ICommand ShowContactsCommand { get; }
        public ICommand ShowAboutCommand { get; }

        public MainWindowViewModel(INavigationService navigationService)
        {
            _navigationService = navigationService ?? throw new ArgumentNullException(nameof(navigationService));

            ShowContactsCommand = new RelayCommand(() => _navigationService.NavigateTo<ContactsListViewModel>());
            ShowAboutCommand = new RelayCommand(() => _navigationService.NavigateTo<AboutViewModel>());

            // При запуске сразу показываем список контактов
            _navigationService.NavigateTo<ContactsListViewModel>();
        }
    }
}
