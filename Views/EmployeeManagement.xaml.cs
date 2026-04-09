using EmployeeManagementSystem.Models;
using EmployeeManagementSystem.Services;
using System.Collections.ObjectModel;
using System.Linq;

namespace EmployeeManagementSystem.Views
{
    public partial class EmployeeManagement : ContentPage
    {
        public ObservableCollection<Employee> Employees { get; set; } = new ObservableCollection<Employee>();
        public ObservableCollection<Employee> FilteredEmployees { get; set; } = new ObservableCollection<Employee>();
        private readonly DatabaseService _databaseService;
        private string _profileImageSource;

        public string ProfileImageSource
        {
            get => _profileImageSource;
            set
            {
                _profileImageSource = value;
                OnPropertyChanged();
            }
        }

        public EmployeeManagement()
        {
            InitializeComponent();
            _databaseService = App.Database;
            ProfileImageSource = Preferences.Get("ProfileImagePath", "logo_app.png");

            LoadEmployeesAsync();
            BindingContext = this;
        }

        private async void LoadEmployeesAsync()
        {
            try
            {
                var employees = await _databaseService.GetEmployeesAsync();
                Employees = new ObservableCollection<Employee>(employees);
                FilteredEmployees = new ObservableCollection<Employee>(Employees);
                OnPropertyChanged(nameof(Employees));
                OnPropertyChanged(nameof(FilteredEmployees));
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"Failed to load employees: {ex.Message}", "OK");
            }
        }

        private void OnSearchTextChanged(object sender, TextChangedEventArgs e)
        {
            var searchText = e.NewTextValue?.ToLower() ?? string.Empty;
            FilteredEmployees.Clear();
            var filtered = Employees.Where(emp =>
                (emp.Name?.ToLower().Contains(searchText) ?? false) ||
                emp.EmployeeID.ToString().Contains(searchText));
            foreach (var emp in filtered)
            {
                FilteredEmployees.Add(emp);
            }
            OnPropertyChanged(nameof(FilteredEmployees));
        }

        private async void OnAddEmployeeClicked(object sender, EventArgs e)
        {
            string name = await DisplayPromptAsync("New Employee", "Enter employee name:");
            if (string.IsNullOrWhiteSpace(name))
                return;

            string email = await DisplayPromptAsync("New Employee", "Enter employee email:");
            if (string.IsNullOrWhiteSpace(email))
                return;

            string department = await DisplayPromptAsync("New Employee", "Enter employee department:");
            if (string.IsNullOrWhiteSpace(department))
                return;

            string position = await DisplayPromptAsync("New Employee", "Enter employee position:");
            if (string.IsNullOrWhiteSpace(position))
                return;

            var newEmployee = new Employee
            {
                Name = name,
                Email = email,
                Department = department,
                Position = position
            };

            await _databaseService.AddEmployeeAsync(newEmployee);
            Employees.Add(newEmployee);
            FilteredEmployees.Add(newEmployee);
            await DisplayAlert("Success", $"Employee '{name}' added successfully!", "OK");
        }

        private async void OnEditEmployeeClicked(object sender, EventArgs e)
        {
            var button = sender as Button;
            var employee = button?.BindingContext as Employee;
            if (employee == null) return;

            string name = await DisplayPromptAsync("Edit Employee", "Employee name:", initialValue: employee.Name);
            if (string.IsNullOrWhiteSpace(name)) return;

            string email = await DisplayPromptAsync("Edit Employee", "Employee email:", initialValue: employee.Email);
            if (string.IsNullOrWhiteSpace(email)) return;

            string department = await DisplayPromptAsync("Edit Employee", "Employee department:", initialValue: employee.Department);
            if (string.IsNullOrWhiteSpace(department)) return;

            string position = await DisplayPromptAsync("Edit Employee", "Employee position:", initialValue: employee.Position);
            if (string.IsNullOrWhiteSpace(position)) return;

            employee.Name = name;
            employee.Email = email;
            employee.Department = department;
            employee.Position = position;

            await _databaseService.UpdateEmployeeAsync(employee);
            LoadEmployeesAsync();
            await DisplayAlert("Success", $"Employee '{name}' updated successfully!", "OK");
        }

        private async void OnDeleteEmployeeClicked(object sender, EventArgs e)
        {
            var button = sender as Button;
            var employee = button?.BindingContext as Employee;
            if (employee == null) return;

            bool confirm = await DisplayAlert("Confirm Delete", $"Are you sure you want to delete {employee.Name}?", "Yes", "No");
            if (!confirm) return;

            await _databaseService.DeleteEmployeeAsync(employee.EmployeeID);
            Employees.Remove(employee);
            FilteredEmployees.Remove(employee);
            await DisplayAlert("Success", $"Employee '{employee.Name}' deleted.", "OK");
        }

        private void OnSearchButtonClicked(object sender, EventArgs e)
        {
            var searchText = SearchEntry.Text?.ToLower() ?? string.Empty;
            FilteredEmployees.Clear();
            var filtered = Employees.Where(emp =>
                (emp.Name?.ToLower().Contains(searchText) ?? false) ||
                emp.EmployeeID.ToString().Contains(searchText));
            foreach (var emp in filtered)
            {
                FilteredEmployees.Add(emp);
            }
            OnPropertyChanged(nameof(FilteredEmployees));
        }

        private async void OnDashboardButtonClicked(object sender, EventArgs e) => await App.NavigateToPage(new Dashboard());
        private async void OnLogOutButtonClicked(object sender, EventArgs e) => await App.LogoutAsync();
        private async void OnLeaveRequestsButtonClicked(object sender, EventArgs e) => await App.NavigateToPage(new LeaveRequests());
        private async void OnAdminSettingsButtonClicked(object sender, EventArgs e) => await App.NavigateToPage(new AdminSettings());
        private async void OnUserSettingsButtonClicked(object sender, EventArgs e) => await App.NavigateToPage(new UserSettings());
    }
}
