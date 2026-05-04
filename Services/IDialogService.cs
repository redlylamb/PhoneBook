using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PhoneBook.Services
{
    public interface IDialogService
    {
        //информация
        void ShowInfo(string message, string title = "Информация");

        //предупреждение
        void ShowWarning(string message, string title = "Предупреждение");

        //сообщение об ошибке
        void ShowError(string message, string title = "Ошибка");

        //запрос подтверждения (да или нет), возвращает true, если пользователь выбрал да
        bool ShowConfirmation(string message, string title = "Подтверждение");
    }
}
