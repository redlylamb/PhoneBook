using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using PhoneBook.Models;
using PhoneBook.Services;

namespace PhoneBook.ViewModels
{
    public class ContactsListViewModel : ObservableObject
    {
        private readonly IDialogService _dialogService;

        private readonly INavigationService _navigation;

        private readonly LabContext _context;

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

        public ICommand EditContactCommand { get; }

        public ContactsListViewModel(
            IDialogService dialogService,
            INavigationService navigation,
            LabContext context)
        {
            _dialogService = dialogService;

            _navigation = navigation;

            _context = context;

            Contacts = new ObservableCollection<Contact>(
                _context.Contacts.ToList());

            AddCommand = new RelayCommand(
                AddContact,
                CanAddContact);

            DeleteCommand = new RelayCommand<Contact>(
                DeleteContact,
                CanDeleteContact);

            EditContactCommand = new RelayCommand<Contact>(
                EditContact,
                CanEditContact);
        }

        private void AddContact()
        {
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

            _context.Contacts.Add(contact);

            _context.SaveChanges();

            Contacts.Add(contact);

            _dialogService.ShowInfo(
                $"Контакт \"{contact.Name}\" успешно добавлен.");

            Name = string.Empty;

            Phone = string.Empty;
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

            return
                (cleaned.StartsWith("+7") &&
                 cleaned.Length == 12 &&
                 long.TryParse(cleaned.Substring(1), out _))
                ||
                (cleaned.Length == 10 &&
                 long.TryParse(cleaned, out _));
        }

        private void DeleteContact(object? param)
        {
            if (param is Contact contact)
            {
                if (_dialogService.ShowConfirmation(
                    $"Удалить контакт \"{contact.Name}\"?"))
                {
                    _context.Contacts.Remove(contact);

                    _context.SaveChanges();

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

        private void EditContact(object? param)
        {
            if (param is Contact contact)
            {
                _navigation.NavigateTo<ContactEditViewModel>(contact);
            }
        }

        private bool CanEditContact(object? param)
        {
            return param is Contact;
        }
    }
}