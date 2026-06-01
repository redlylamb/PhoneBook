using System.Windows.Input;
using PhoneBook.Models;
using PhoneBook.Services;

namespace PhoneBook.ViewModels
{
    public class ContactEditViewModel :
        ObservableObject,
        INavigationAware
    {
        private readonly INavigationService _navigation;

        private readonly LabContext _context;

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
            LabContext context)
        {
            _navigation = navigation;

            _context = context;

            SaveCommand = new RelayCommand(Save);

            CancelCommand = new RelayCommand(
                () => _navigation.NavigateTo<ContactsListViewModel>());
        }

        private void Save()
        {
            _context.SaveChanges();

            _navigation.NavigateTo<ContactsListViewModel>();
        }

        public void OnNavigatedTo(object? parameter)
        {
            if (parameter is Contact c)
            {
                _contact = c;

                OnPropertyChanged(nameof(EditName));

                OnPropertyChanged(nameof(EditPhone));
            }
        }
    }
}