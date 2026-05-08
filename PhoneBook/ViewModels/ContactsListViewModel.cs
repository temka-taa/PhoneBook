using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using PhoneBook.Models;
using PhoneBook.Services;

namespace PhoneBook.ViewModels
{
    public class ContactsListViewModel : ObservableObject
    {
        private readonly IDialogService _dialogService;
        private readonly INavigationService _navigationService;

        public ObservableCollection<Contact> Contacts { get; }

        private string _name = string.Empty;
        public string Name { get => _name; set => Set(ref _name, value); }

        private string _phone = string.Empty;
        public string Phone { get => _phone; set => Set(ref _phone, value); }

        private Contact? _selectedContact;
        public Contact? SelectedContact
        {
            get => _selectedContact;
            set => Set(ref _selectedContact, value);
        }

        public ICommand AddCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand EditContactCommand { get; } // новая команда

        public ContactsListViewModel(IDialogService dialogService, INavigationService navigationService)
        {
            _dialogService = dialogService ?? throw new ArgumentNullException(nameof(dialogService));
            _navigationService = navigationService ?? throw new ArgumentNullException(nameof(navigationService));
            Contacts = new ObservableCollection<Contact>();

            AddCommand = new RelayCommand(AddContact, CanAddContact);
            DeleteCommand = new RelayCommand<Contact>(
                execute: _ => DeleteContact(),
                canExecute: _ => CanDeleteContact()
            );
            EditContactCommand = new RelayCommand<Contact>(
                execute: param => { if (param is Contact c) EditContact(c); },
                canExecute: param => param is Contact
                );
        }

        private void EditContact(Contact? contact)
        {
            if (contact == null) return;
            // Переход к экрану редактирования с передачей контакта
            _navigationService.NavigateTo<ContactEditViewModel>(contact);
        }

        // Старые методы AddContact, DeleteContact остаются без изменений, но теперь
        // в методе AddContact после успешного добавления можно оставить сообщение.
        private void AddContact()
        {
            if (Contacts.Any(c => c.Phone == Phone.Trim()))
            {
                _dialogService.ShowWarning("Контакт с таким номером уже существует!");
                return;
            }
            try
            {
                var contact = new Contact(Name.Trim(), Phone.Trim());
                Contacts.Add(contact);
                _dialogService.ShowInfo($"Контакт '{contact.Name}' успешно добавлен.");
                Name = string.Empty;
                Phone = string.Empty;
            }
            catch (ArgumentException)
            {
                _dialogService.ShowError("Некорректные данные. Проверьте имя и формат телефона.");
            }
        }

        private bool CanAddContact() =>
            !string.IsNullOrWhiteSpace(Name) &&
            !string.IsNullOrWhiteSpace(Phone) &&
            IsPhoneValid(Phone.Trim());

        private void DeleteContact()
        {
            if (SelectedContact == null) return;
            if (_dialogService.ShowConfirmation($"Удалить контакт '{SelectedContact.Name}'?"))
            {
                Contacts.Remove(SelectedContact);
                _dialogService.ShowInfo("Контакт удалён.");
            }
        }

        private bool CanDeleteContact() => SelectedContact != null;

        private bool IsPhoneValid(string phone)
        {
            string digits = new string(phone.Where(char.IsDigit).ToArray());
            if (phone.StartsWith("+7")) return digits.Length == 11;
            return digits.Length == 10;
        }
    }
}