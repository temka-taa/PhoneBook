using PhoneBook.ViewModels;
using System;
using System.Collections.Generic;
using System.Text;
using System.Collections.ObjectModel;
using System.Windows.Input;
using PhoneBook.Models;

namespace PhoneBook.Models
{
    public class MainViewModel : ObservableObject
    {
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
        public MainViewModel()
        {
            Contacts = new ObservableCollection<Contact>();

            AddCommand = new RelayCommand(AddContact, CanAddContact);
            DeleteCommand = new RelayCommand<Contact>(
                execute: _ => DeleteContact(),
                canExecute: _ => CanDeleteContact()
            );
        }

        private void AddContact()
        {
            try
            {
                var contact = new Contact(Name.Trim(), Phone.Trim());
                Contacts.Add(contact);
                Name = string.Empty;
                Phone = string.Empty;
            }
            catch (ArgumentException)
            {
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
            if (SelectedContact != null)
                Contacts.Remove(SelectedContact);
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
