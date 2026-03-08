using SQLite;

namespace EmployeeManagementSystem.Models
{
    [Table("Departments")]
    public class DepartmentEntity
    {
        [PrimaryKey, AutoIncrement]
        public int DepartmentID { get; set; }

        [NotNull]
        public string DepartmentName { get; set; } = "";
    }
}
