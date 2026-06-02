using Microsoft.EntityFrameworkCore;
using PhoneBook.Models;
using PhoneBook.Services;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;

namespace PhoneBook.ViewModels
{
    public class ContactsListViewModel : ObservableObject
    {
        private readonly IDialogService _dialogService;
        private readonly INavigationService _navigation;

        // ЛР14
        private readonly IDbContextFactory<LabContext> _contextFactory;

        public ObservableCollection<Contact> Contacts { get; set; }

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
            IDbContextFactory<LabContext> contextFactory)
        {
            _dialogService = dialogService;
            _navigation = navigation;
            _contextFactory = contextFactory;

            // ЛР14
            using (var context = _contextFactory.CreateDbContext())
            {
                Contacts = new ObservableCollection<Contact>(
                    context.Contacts.ToList());
            }

            AddCommand = new RelayCommand(AddContact, CanAddContact);

            DeleteCommand = new RelayCommand<Contact>(
                DeleteContact,
                CanDeleteContact);

            EditContactCommand = new RelayCommand<Contact>(
                EditContact,
                CanEditContact);
        }

        private void AddContact()
        {
            try
            {
                using (var context = _contextFactory.CreateDbContext())
                {
                    var contact = new Contact
                    {
                        Name = Name.Trim(),
                        Phone = Phone.Trim()
                    };

                    context.Contacts.Add(contact);

                    context.SaveChanges();

                    Contacts.Add(contact);
                }

                Name = string.Empty;
                Phone = string.Empty;

                _dialogService.ShowInfo("Контакт добавлен");
            }
            catch
            {
                _dialogService.ShowError("Ошибка добавления");
            }
        }

        private bool CanAddContact()
        {
            return !string.IsNullOrWhiteSpace(Name)
                   && !string.IsNullOrWhiteSpace(Phone);
        }

        private void DeleteContact(object? param)
        {
            if (param is Contact contact)
            {
                try
                {
                    using (var context =
                           _contextFactory.CreateDbContext())
                    {
                        var dbContact =
                            context.Contacts.Find(contact.Id);

                        if (dbContact != null)
                        {
                            context.Contacts.Remove(dbContact);

                            context.SaveChanges();
                        }
                    }

                    Contacts.Remove(contact);

                    _dialogService.ShowInfo("Контакт удалён");
                }
                catch
                {
                    _dialogService.ShowError("Ошибка удаления");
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