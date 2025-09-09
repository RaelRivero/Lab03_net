using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //var students = DataTableConn();
            var students = DataReaderConn();

            //Console.WriteLine("Lista de estudiantes:");
            //foreach (var student in students)
            //{
            //    Console.WriteLine($"{student.StudentId} - {student.FirstName} {student.LastName}");
            //}

            //Console.ReadLine();

            Console.WriteLine("Lista de estudiantes:");
            foreach (var student in students)
            {
                Console.WriteLine($"{student.StudentId} - {student.FirstName} {student.LastName}");
            }

            Console.ReadLine();
        }

        static List<Student> DataTableConn()
        {
            List<Student> students = new List<Student>();

            try
            {
                SqlConnection sqlConnection = new SqlConnection("Data Source=LAB1502-023\\SQLEXPRESS;" +
                    "Initial Catalog=Tecsup2023BD;" +
                    "User ID=user1;" +                  
                    "Password=admin123;" +
                    "Integrated Security=True;" +
                    "TrustServerCertificate=true");

                sqlConnection.Open();

                SqlCommand sqlCommand = new SqlCommand("SELECT * FROM Students", sqlConnection);

                SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(sqlCommand);

                DataTable dataTable = new DataTable();

                sqlDataAdapter.Fill(dataTable);

                foreach (DataRow row in dataTable.Rows)
                {
                    students.Add(new Student
                    {
                        StudentId = Convert.ToInt32(row["StudentId"]),
                        FirstName = row["FirstName"].ToString(),
                        LastName = row["LastName"].ToString()
                    });
                }

                sqlConnection.Close();

            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }

            return students;
        }

        static List<Student> DataReaderConn()
        {
            List<Student> students = new List<Student>();

            try
            {
                string connectionString = "Data Source=LAB1502-023\\SQLEXPRESS;" +
                                          "Initial Catalog=Tecsup2023BD;" +
                                          "User ID=user1;" +
                                          "Password=admin123;" +
                                          "TrustServerCertificate=true;";

                using (SqlConnection sqlConnection = new SqlConnection(connectionString))
                {
                    sqlConnection.Open();

                    string query = "SELECT StudentId, FirstName, LastName FROM Students";

                    using (SqlCommand sqlCommand = new SqlCommand(query, sqlConnection))
                    using (SqlDataReader reader = sqlCommand.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int studentId = reader.GetInt32(0);
                            string firstName = reader.GetString(1);
                            string lastName = reader.GetString(2);

                            students.Add(new Student
                            {
                                StudentId = studentId,
                                FirstName = firstName,
                                LastName = lastName
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }

            return students;
        }

    }
}
