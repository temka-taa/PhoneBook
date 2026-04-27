using System;
using System.Collections.Generic;
using System.Text;
using PhoneBook.ViewModels;

namespace PhoneBook.Models
{
    public class Contact : ObservableObject
    {
        private string _name = string.Empty;
        private string _phone = string.Empty;
        // Допишите конструктор, который вызовет метод Validate для проверки значений.
        // Если некорректные – выбросить исключение
        public Contact(string name, string phone) 
        {
            _name = name;
            _phone = phone;
            if (!Validate()) throw new ArgumentException("Некорректное имя или телефон");
        }
        public string Name
        {
            get => _name;
            set
            {
                // TODO: допишите установку _name и вызов
                // события изменения свойства
                if (Set(ref _name, value)) OnPropertyChanged(nameof(Name));
            }
        }
        public string Phone
        {
            get => _phone;
            set
            {
                // TODO: допишите установку _phone и вызов
                // события изменения свойства
                if (Set(ref _phone, value))
                    OnPropertyChanged(nameof(Phone));
            }
        }
        // TODO: добавьте метод Validate(), который
        // проверяет, что Name не пуст и Phone
        // соответствует формату +7XXXXXXXXXX (или без кода страны)
        // Метод должен возвращать bool
        public bool Validate()
        {
            if (string.IsNullOrWhiteSpace(_name))
                return false;
            // Телефон: либо +7 и 10 цифр, либо просто 10 цифр (допустим без кода страны)
            string cleaned = new string(_phone.Where(char.IsDigit).ToArray());
            if (_phone.StartsWith("+7"))
                return cleaned.Length == 11; // +7 + 10 цифр = 11 цифр
            return cleaned.Length == 10;     // только 10 цифр без кода
        }
    }
}
