using EmployeeManagementSystem.Models;
using SQLite;
using System.Security.Cryptography;
using System.Text;

namespace EmployeeManagementSystem.Services
{
    public class DatabaseService
    {
        private readonly SQLiteAsyncConnection _database;

        public DatabaseService()
        {
            string dbPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "employees.db3");
            _database = new SQLiteAsyncConnection(dbPath);
            _database.CreateTableAsync<Employee>().Wait();
            _database.CreateTableAsync<UserAccount>().Wait();
            _database.CreateTableAsync<LeaveRequest>().Wait();
            _database.CreateTableAsync<DepartmentEntity>().Wait();
        }

        // --- Password Hashing ---
        public static string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(bytes);
        }

        public static bool VerifyPassword(string password, string hash)
        {
            return HashPassword(password) == hash;
        }

        // --- Employee CRUD ---
        public async Task AddEmployeeAsync(Employee employee)
        {
            await _database.InsertAsync(employee);
        }

        public async Task<List<Employee>> GetEmployeesAsync()
        {
            return await _database.Table<Employee>().ToListAsync();
        }

        public async Task UpdateEmployeeAsync(Employee employee)
        {
            await _database.UpdateAsync(employee);
        }

        public async Task DeleteEmployeeAsync(int employeeId)
        {
            var employee = await _database.Table<Employee>()
                                           .FirstOrDefaultAsync(e => e.EmployeeID == employeeId);
            if (employee != null)
            {
                await _database.DeleteAsync(employee);
            }
        }

        public async Task<Employee> GetEmployeeByIdAsync(int employeeId)
        {
            return await _database.Table<Employee>()
                                  .FirstOrDefaultAsync(e => e.EmployeeID == employeeId);
        }

        public async Task<List<Employee>> GetEmployeesByDepartmentAsync(string department)
        {
            var all = await _database.Table<Employee>().ToListAsync();
            return all.Where(e => e.Department != null && e.Department.ToLower() == department.ToLower()).ToList();
        }

        public async Task<List<Employee>> GetEmployeesByNameAsync(string name)
        {
            var all = await _database.Table<Employee>().ToListAsync();
            return all.Where(e => e.Name != null && e.Name.ToLower().Contains(name.ToLower())).ToList();
        }

        public async Task<List<Employee>> GetEmployeesByPositionAsync(string position)
        {
            var all = await _database.Table<Employee>().ToListAsync();
            return all.Where(e => e.Position != null && e.Position.ToLower() == position.ToLower()).ToList();
        }

        // --- Leave Request CRUD ---
        public async Task AddLeaveRequestAsync(LeaveRequest leaveRequest)
        {
            await _database.InsertAsync(leaveRequest);
        }

        public async Task<List<LeaveRequest>> GetLeaveRequestsAsync()
        {
            return await _database.Table<LeaveRequest>().ToListAsync();
        }

        public async Task UpdateLeaveRequestAsync(LeaveRequest leaveRequest)
        {
            await _database.UpdateAsync(leaveRequest);
        }

        public async Task DeleteLeaveRequestAsync(int leaveRequestId)
        {
            var leaveRequest = await _database.Table<LeaveRequest>()
                                              .FirstOrDefaultAsync(r => r.LeaveRequestID == leaveRequestId);
            if (leaveRequest != null)
            {
                await _database.DeleteAsync(leaveRequest);
            }
        }

        // --- User Account CRUD ---
        public async Task<List<UserAccount>> GetUserAccountsAsync()
        {
            return await _database.Table<UserAccount>().ToListAsync();
        }

        public async Task AddUserAccountAsync(UserAccount userAccount)
        {
            await _database.InsertAsync(userAccount);
        }

        public async Task<UserAccount> AuthenticateUserAsync(string email)
        {
            return await _database.Table<UserAccount>()
                                      .FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task<UserAccount> GetUserByEmailAsync(string email)
        {
            return await _database.Table<UserAccount>()
                                  .FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task<UserAccount> GetUserByIdAsync(int userId)
        {
            return await _database.Table<UserAccount>()
                                  .FirstOrDefaultAsync(u => u.UserID == userId);
        }

        public async Task<bool> UpdateUserEmailAndPasswordAsync(int userId, string newEmail, string newPassword)
        {
            var user = await _database.Table<UserAccount>().FirstOrDefaultAsync(u => u.UserID == userId);
            if (user != null)
            {
                user.Email = newEmail;
                user.PasswordHash = HashPassword(newPassword);
                await _database.UpdateAsync(user);
                return true;
            }
            return false;
        }

        public async Task<bool> UpdateUserPasswordAsync(string email, string newPassword)
        {
            var user = await _database.Table<UserAccount>().FirstOrDefaultAsync(u => u.Email == email);
            if (user != null)
            {
                user.PasswordHash = HashPassword(newPassword);
                await _database.UpdateAsync(user);
                return true;
            }
            return false;
        }

        public async Task UpdateUserAccountAsync(UserAccount user)
        {
            await _database.UpdateAsync(user);
        }

        // --- Department CRUD ---
        public async Task AddDepartmentAsync(DepartmentEntity department)
        {
            await _database.InsertAsync(department);
        }

        public async Task<List<DepartmentEntity>> GetDepartmentsAsync()
        {
            return await _database.Table<DepartmentEntity>().ToListAsync();
        }

        public async Task DeleteDepartmentAsync(int departmentId)
        {
            var dept = await _database.Table<DepartmentEntity>()
                                      .FirstOrDefaultAsync(d => d.DepartmentID == departmentId);
            if (dept != null)
            {
                await _database.DeleteAsync(dept);
            }
        }

        public async Task<DepartmentEntity> GetDepartmentByNameAsync(string name)
        {
            var all = await _database.Table<DepartmentEntity>().ToListAsync();
            return all.FirstOrDefault(d => d.DepartmentName != null && d.DepartmentName.ToLower() == name.ToLower());
        }
    }
}
