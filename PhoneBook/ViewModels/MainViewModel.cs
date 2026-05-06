using PhoneBook.Models;
using PhoneBook.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using System.Windows.Input;
using System.Linq;

namespace PhoneBook.ViewModels
{
    public class MainViewModel : ObservableObject
    {
        private readonly IDialogService _dialogService;
        public ObservableCollection<Contact> Contacts { get; }

        private string _name = string.Empty;
        public string Name
        {
            get => _name;
            set => Set(ref _name, value);
        }
        private string _phone = string.Empty;
        public string Phone
        {
            get => _phone;
            set => Set(ref _phone, value);
        }
        private Contact? _selectedContact;
        public Contact? SelectedContact
        {
            get => _selectedContact;
            set => Set(ref _selectedContact, value);
        }


        public ICommand AddCommand { get; }
        public ICommand DeleteCommand { get; }


        public MainViewModel(IDialogService dialogService)
        {
            _dialogService = dialogService ?? throw new ArgumentNullException(nameof(dialogService));
            Contacts = new ObservableCollection<Contact>();

            AddCommand = new RelayCommand(AddContact, CanAddContact);
            DeleteCommand = new RelayCommand<Contact>(
                execute: _ => DeleteContact(),
                canExecute: _ => CanDeleteContact()
            );
        }

        private void AddContact()
        {
            if (Contacts.Any(c => c.Phone == Phone.Trim()))
            {
                _dialogService.ShowWarning("контакт с таким номером уже существует!");
                return;
            }
             
            try
            {
                var contact = new Contact(Name.Trim(), Phone.Trim());
                Contacts.Add(contact);
                _dialogService.ShowInfo($"Контакт '{contact.Name}' успешно добавлен");

                Name = string.Empty;
                Phone = string.Empty;
            }
            catch (ArgumentException)
            {
                _dialogService.ShowError("Некорректные данные. Проверьте имя и формат телефона.");
            }
        }
        private bool CanAddContact()
        {
            return !string.IsNullOrWhiteSpace(Name) &&
                   !string.IsNullOrWhiteSpace(Phone) &&
                   IsPhoneValid(Phone.Trim());
        }
        private void DeleteContact()
        {
            if (SelectedContact == null) return;
            bool confirmed = _dialogService.ShowConfirmation($"Вы действительно хотите удалить контакт '{SelectedContact.Name}'?");
            if (confirmed)
            {
                Contacts.Remove(SelectedContact);
                _dialogService.ShowInfo("Контакт удалён.");
            }
        }
        private bool CanDeleteContact() => SelectedContact != null;
        private bool IsPhoneValid(string phone)
        {
            string digits = new string(phone.Where(char.IsDigit).ToArray());
            if (phone.StartsWith("+7"))
                return digits.Length == 11;
            return digits.Length == 10;
        }
    }
}
