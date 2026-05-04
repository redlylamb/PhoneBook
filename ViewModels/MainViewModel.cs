using PhoneBook.Models;
using PhoneBook.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using PhoneBook.Services;

namespace PhoneBook.ViewModels
{
    public class MainViewModel : ObservableObject
    {
        //коллекция, которая автоматически обновляет пользовательский интерфейс (ui) при добавлении/удалении элементов
        public ObservableCollection<Contact> Contacts { get; }

        private string _name = string.Empty;
        private readonly IDialogService _dialogService;
        public string Name
        {
            get => _name;
            //уведомление view, обновление CanExecute команд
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

            //удаление с параметром (получает SelectedContact из View через CommandParameter)
            DeleteCommand = new RelayCommand<Contact>(
                execute: (param) => DeleteContact(param),
                canExecute: (param) => CanDeleteContact(param)
            );
        }

        private void AddContact()
        {
            //проверка на дубликат по номеру телефона
            if (Contacts.Any(c => c.Phone == Phone.Trim()))
            {
                _dialogService.ShowWarning("Контакт с таким номером уже существует!");
                //прерываем выполнение
                return;
            }
            var contact = new Contact(Name.Trim(), Phone.Trim());
            Contacts.Add(contact);

            Name = string.Empty;
            Phone = string.Empty;
        }

        private bool CanAddContact()
        {
            //проверка
            if (string.IsNullOrWhiteSpace(Name) || string.IsNullOrWhiteSpace(Phone))
                return false;
            //статический метод валидации (можно вынести логику)
            string cleaned = Phone.Trim().Replace(" ", "").Replace("-", "");
            bool validPhone = (cleaned.StartsWith("+7") && cleaned.Length == 12 && long.TryParse(cleaned.Substring(1), out _))
                              || (cleaned.Length == 10 && long.TryParse(cleaned, out _));
            return validPhone;
        }

        private void DeleteContact(object? param)
        {
            if (param is Contact contact)
            {
                if (_dialogService.ShowConfirmation($"Удалить контакт \"{contact.Name}\"?"))
                {
                    Contacts.Remove(contact);
                    _dialogService.ShowInfo($"Контакт \"{contact.Name}\" удалён.");
                }
            }
        }

        private bool CanDeleteContact(object? param)
        {
            return param is Contact;
        }
    }
}
