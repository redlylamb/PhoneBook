using PhoneBook.Models;
using PhoneBook.Services;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;

namespace PhoneBook.ViewModels
{
    public class MainViewModel : ObservableObject
    {
        private readonly IDialogService _dialogService;

        private readonly LabContext _context;

        //коллекция контактов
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

        public MainViewModel(
            IDialogService dialogService,
            LabContext context)
        {
            _dialogService = dialogService
                ?? throw new ArgumentNullException(nameof(dialogService));

            _context = context;

            // загрузка контактов из БД
            Contacts = new ObservableCollection<Contact>(
                _context.Contacts.ToList());

            AddCommand = new RelayCommand(
                AddContact,
                CanAddContact);

            DeleteCommand = new RelayCommand<Contact>(
                execute: (param) => DeleteContact(param),
                canExecute: (param) => CanDeleteContact(param));
        }

        private void AddContact()
        {
            // проверка на дубликат
            if (Contacts.Any(c => c.Phone == Phone.Trim()))
            {
                _dialogService.ShowWarning(
                    "Контакт с таким номером уже существует!");

                return;
            }

            var contact = new Contact
            {
                Name = Name.Trim(),
                Phone = Phone.Trim()
            };
            try
            {
                // добавление в БД
                _context.Contacts.Add(contact);

                _context.SaveChanges();

                // добавление в UI
                Contacts.Add(contact);

                Name = string.Empty;

                Phone = string.Empty;
            }
            catch (Exception ex)
            {
                _dialogService.ShowError($"Не получилось( {ex.Message}");
            }
            
        }

        private bool CanAddContact()
        {
            if (string.IsNullOrWhiteSpace(Name) ||
                string.IsNullOrWhiteSpace(Phone))
            {
                return false;
            }

            string cleaned = Phone
                .Trim()
                .Replace(" ", "")
                .Replace("-", "");

            bool validPhone =
                (cleaned.StartsWith("+7") &&
                 cleaned.Length == 12 &&
                 long.TryParse(cleaned.Substring(1), out _))
                ||
                (cleaned.Length == 10 &&
                 long.TryParse(cleaned, out _));

            return validPhone;
        }

        private void DeleteContact(object? param)
        {
            if (param is Contact contact)
            {
                if (_dialogService.ShowConfirmation(
                    $"Удалить контакт \"{contact.Name}\"?"))
                {
                    // удаление из БД
                    _context.Contacts.Remove(contact);

                    _context.SaveChanges();

                    // удаление из UI
                    Contacts.Remove(contact);

                    _dialogService.ShowInfo(
                        $"Контакт \"{contact.Name}\" удалён.");
                }
            }
        }

        private bool CanDeleteContact(object? param)
        {
            return param is Contact;
        }
    }
}