using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using PhoneBook.ViewModels;

namespace PhoneBook.Models
{
    public class Contact : ObservableObject
    {
        private string _name = string.Empty;
        private string _phone = string.Empty;

        public Contact(string name, string phone)
        {
            //временно присваиваем поля напрямую, чтобы не вызывать set до валидации
            _name = name;
            _phone = phone;
            if (!Validate())
                throw new ArgumentException("Некорректные данные контакта: имя не должно быть пустым, телефон должен соответствовать формату +7XXXXXXXXXX или состоять из 10 цифр.");
        }

        public string Name
        {
            get => _name;
            set
            {
                if (_name != value)
                {
                    _name = value;
                    //уведомление View об изменении
                    OnPropertyChanged(); 
                }
            }
        }

        public string Phone
        {
            get => _phone;
            set
            {
                if (_phone != value)
                {
                    _phone = value;
                    OnPropertyChanged();
                }
            }
        }

        //имя не пустое, телефон начинается с +7 и содержит 12 символов, либо без кода страны (ровно 10 цифр)
        public bool Validate()
        {
            if (string.IsNullOrWhiteSpace(_name))
                return false;

            //убрать все пробелы и дефисы для проверки
            string cleaned = _phone.Replace(" ", "").Replace("-", "");

            //всего 12 символов, начинается с +7, остальные 10 цифр
            if (cleaned.StartsWith("+7") && cleaned.Length == 12 && long.TryParse(cleaned.Substring(1), out _))
                return true;

            //без кода страны(ровно 10 цифр)
            if (cleaned.Length == 10 && long.TryParse(cleaned, out _))
                return true;

            return false;
        }
    }
}
