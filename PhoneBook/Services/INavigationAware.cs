using System;
using System.Collections.Generic;
using System.Text;

namespace PhoneBook.Services
{
    /// <summary>Интерфейс для ViewModel, которым нужны параметры при навигации.</summary>
    public interface INavigationAware
    {
        /// <summary>Вызывается сервисом навигации после создания ViewModel.</summary>
        void OnNavigatedTo(object? parameter);
    }
}
