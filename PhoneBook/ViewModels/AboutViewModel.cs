using System;
using System.Collections.Generic;
using System.Text;

namespace PhoneBook.ViewModels
{
    /// <summary>ViewModel для экрана "О программе".</summary>
    public class AboutViewModel : ObservableObject
    {
        public string AppName => "Телефонная книга MVVM";
        public string Version => "Версия 2.0 (с навигацией)";
    }
}
