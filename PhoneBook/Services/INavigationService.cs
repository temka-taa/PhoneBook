using System;
using System.Collections.Generic;
using System.Text;

namespace PhoneBook.Services
{
    /// <summary>Сервис навигации. Управляет текущим экраном.</summary>
    public interface INavigationService
    {
        /// <summary>Текущая ViewModel (для привязки в ContentControl).</summary>
        object? CurrentViewModel { get; }

        /// <summary>Перейти к экрану типа TViewModel.</summary>
        /// <param name="parameter">Опциональный параметр (например, контакт для редактирования).</param>
        void NavigateTo<TViewModel>(object? parameter = null) where TViewModel : class;
    }
}
