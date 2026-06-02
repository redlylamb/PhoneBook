using Microsoft.EntityFrameworkCore;
using PhoneBook.Models;
using PhoneBook.Services;
using System.Windows.Input;

namespace PhoneBook.ViewModels
{
    public class ContactEditViewModel :
        ObservableObject,
        INavigationAware
    {
        private readonly INavigationService _navigation;

        // ЛР14
        private readonly IDbContextFactory<LabContext> _contextFactory;

        private Contact _contact = null!;

        public string EditName
        {
            get => _contact.Name;
            set
            {
                _contact.Name = value;
                OnPropertyChanged();
            }
        }

        public string EditPhone
        {
            get => _contact.Phone;
            set
            {
                _contact.Phone = value;
                OnPropertyChanged();
            }
        }

        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }

        public ContactEditViewModel(
            INavigationService navigation,
            IDbContextFactory<LabContext> contextFactory)
        {
            _navigation = navigation;
            _contextFactory = contextFactory;

            SaveCommand = new RelayCommand(SaveChanges);

            CancelCommand = new RelayCommand(() =>
                _navigation.NavigateTo<ContactsListViewModel>());
        }

        public void OnNavigatedTo(object? parameter)
        {
            if (parameter is Contact contact)
            {
                _contact = contact;
            }
        }

        // ЛР14
        private void SaveChanges()
        {
            using (var context =
                   _contextFactory.CreateDbContext())
            {
                // Fetch
                var contactToUpdate =
                    context.Contacts.Find(_contact.Id);

                if (contactToUpdate != null)
                {
                    // Modify
                    contactToUpdate.Name = EditName;
                    contactToUpdate.Phone = EditPhone;

                    // Save
                    context.SaveChanges();
                }
            }

            _navigation.NavigateTo<ContactsListViewModel>();
        }
    }
}