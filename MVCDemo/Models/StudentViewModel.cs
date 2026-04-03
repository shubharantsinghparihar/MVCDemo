using Microsoft.Data.SqlClient;
using MVCDemo.Models;
namespace MVCDemo.Models
{
    public class StudentViewModel
    {
        string connectionString = "Data Source=(LocalDB)\\MSSQLLocalDB;Initial Catalog=LabDB;Integrated Security=True;";
        /*
        public List<Student> GetStudents()
        {
            var students = new List<Student>();

            using (var connection = new SqlConnection(connectionString))
            using (var command = new SqlCommand("SELECT No, Name, Address, EMail, Age, IsEMailValidated FROM dbo.Student", connection))
            {
                connection.Open();
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var student = new Student();
                        student.No = reader.GetInt32(reader.GetOrdinal("No"));
                        student.Name = reader.GetString(reader.GetOrdinal("Name"));
                        student.Address = reader.GetString(reader.GetOrdinal("Address"));
                        student.EMail = reader.GetString(reader.GetOrdinal("EMail"));
                        student.Age = reader.GetInt32(reader.GetOrdinal("Age"));
                        student.IsEMailValidated = reader.GetBoolean(reader.GetOrdinal("IsEMailValidated"));
                        students.Add(student);
                    }
                }
            }

            return students;
        }
        */

        // Robust implementation — parameterized, disposes connections, schema-qualified
        public List<Student> GetStudents()
        {
            var students = new List<Student>();

            using (var connection = new SqlConnection(connectionString))
            using (var command = new SqlCommand("SELECT No, Name, Address, EMail, Age, IsEMailValidated FROM dbo.Student", connection))
            {
                connection.Open();
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var student = new Student
                        {
                            No = reader.GetInt32(reader.GetOrdinal("No")),
                            Name = reader.IsDBNull(reader.GetOrdinal("Name")) ? string.Empty : reader.GetString(reader.GetOrdinal("Name")),
                            Address = reader.IsDBNull(reader.GetOrdinal("Address")) ? string.Empty : reader.GetString(reader.GetOrdinal("Address")),
                            EMail = reader.IsDBNull(reader.GetOrdinal("EMail")) ? string.Empty : reader.GetString(reader.GetOrdinal("EMail")),
                            Age = reader.GetInt32(reader.GetOrdinal("Age")),
                            IsEMailValidated = reader.GetBoolean(reader.GetOrdinal("IsEMailValidated"))
                        };
                        students.Add(student);
                    }
                }
            }

            return students;
        }
        public Student GetStudent(int No)
        {
            List<Student> students = GetStudents();
            Student filteredStudent = (from student in students
                                       where student.No == No
                                       select student).First();
            return filteredStudent;
        }
        /*
        public int AddStudent(Student student)
        {
            const string sql = "INSERT INTO dbo.Student (Name, Address, Age, EMail, IsEMailValidated) VALUES (@Name, @Address, @Age, @EMail, @IsEMailValidated)";
            using (var connection = new SqlConnection(connectionString))
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@Name", student.Name ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@Address", student.Address ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@Age", student.Age);
                command.Parameters.AddWithValue("@EMail", student.EMail ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@IsEMailValidated", student.IsEMailValidated);

                connection.Open();
                return command.ExecuteNonQuery();
            }
        }
        */

        // Robust, parameterized insert
        public int AddStudent(Student student)
        {
            const string sql = "INSERT INTO dbo.Student (Name, Address, Age, EMail, IsEMailValidated) VALUES (@Name, @Address, @Age, @EMail, @IsEMailValidated)";
            using (var connection = new SqlConnection(connectionString))
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@Name", (object)student.Name ?? DBNull.Value);
                command.Parameters.AddWithValue("@Address", (object)student.Address ?? DBNull.Value);
                command.Parameters.AddWithValue("@Age", student.Age);
                command.Parameters.AddWithValue("@EMail", (object)student.EMail ?? DBNull.Value);
                command.Parameters.AddWithValue("@IsEMailValidated", student.IsEMailValidated);

                connection.Open();
                return command.ExecuteNonQuery();
            }
        }

        /*
        public int AddStudentViaProcedure(Student student)
        {
            // Ensure stored procedure is schema-qualified. Use parameterized command.
            using (var connection = new SqlConnection(connectionString))
            using (var command = new SqlCommand("dbo.AddRecord", connection))
            {
                command.CommandType = System.Data.CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@Name", student.Name ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@Address", student.Address ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@Age", student.Age);
                command.Parameters.AddWithValue("@EMail", student.EMail ?? (object)DBNull.Value);

                connection.Open();
                return command.ExecuteNonQuery();
            }
        }
        */

        // New AddStudentViaProcedure: try stored procedure, fallback to INSERT if proc is missing.
        public int AddStudentViaProcedure(Student student)
        {
            try
            {
                using (var connection = new SqlConnection(connectionString))
                using (var command = new SqlCommand("dbo.AddRecord", connection))
                {
                    command.CommandType = System.Data.CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@Name", (object)student.Name ?? DBNull.Value);
                    command.Parameters.AddWithValue("@Address", (object)student.Address ?? DBNull.Value);
                    command.Parameters.AddWithValue("@Age", student.Age);
                    command.Parameters.AddWithValue("@EMail", (object)student.EMail ?? DBNull.Value);

                    connection.Open();
                    return command.ExecuteNonQuery();
                }
            }
            catch (Microsoft.Data.SqlClient.SqlException ex) when (ex.Number == 2812)
            {
                // 2812 = Could not find stored procedure. Fall back to inline insert.
                return AddStudent(student);
            }
        }
        public int UpdateStudent(Student student)
        {
            const string sql = "UPDATE dbo.Student SET Name = @Name, Address = @Address, Age = @Age, EMail = @EMail WHERE No = @No";
            using (var connection = new SqlConnection(connectionString))
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@Name", student.Name ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@Address", student.Address ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@Age", student.Age);
                command.Parameters.AddWithValue("@EMail", student.EMail ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@No", student.No);

                connection.Open();
                return command.ExecuteNonQuery();
            }
        }
        public int RemoveStudent(int No)
        {
            const string sql = "DELETE FROM dbo.Student WHERE No = @No";
            using (var connection = new SqlConnection(connectionString))
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@No", No);
                connection.Open();
                return command.ExecuteNonQuery();
            }
        }
    }
}
