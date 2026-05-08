using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;
using PhoneBook.Models;
using PhoneBook.Services;

namespace PhoneBook.ViewModels
{
    public class ContactEditViewModel : ObservableObject, INavigationAware
    {
        private readonly INavigationService _navigationService;
        private Contact? _contact;

        public string EditName
        {
            get => _contact?.Name ?? string.Empty;
            set { if (_contact != null) { _contact.Name = value; OnPropertyChanged(); } }
        }
        public string EditPhone
        {
            get => _contact?.Phone ?? string.Empty;
            set { if (_contact != null) { _contact.Phone = value; OnPropertyChanged(); } }
        }

        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }

        public ContactEditViewModel(INavigationService navigationService)
        {
            _navigationService = navigationService;
            SaveCommand = new RelayCommand(() => _navigationService.NavigateTo<ContactsListViewModel>());
            CancelCommand = new RelayCommand(() => _navigationService.NavigateTo<ContactsListViewModel>());
        }

        public void OnNavigatedTo(object? parameter)
        {
            if (parameter is Contact c)
            {
                _contact = c;
                OnPropertyChanged(nameof(EditName));
                OnPropertyChanged(nameof(EditPhone));
            }
        }
    }
}