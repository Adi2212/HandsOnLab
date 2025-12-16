using Microsoft.Data.SqlClient;

namespace handsOnLab.Models
{
    public class StudentViewModel
    {
        string constr = "Data Source=(LocalDB)\\MSSQLLocalDB;Initial Catalog=EmpDB;Integrated Security=True;";
        public List<Student> GetStudents()
        {
            List<Student> students = new List<Student>();
            SqlConnection con= new SqlConnection(constr);
            con.Open();
            SqlCommand command = new SqlCommand("select * from Student", con);

            SqlDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                Student student = new Student();
                student.No = Convert.ToInt32(reader["no"]);
                student.Name = reader["name"].ToString();
                student.Email = reader["Email"].ToString();
                student.Address = reader["Address"].ToString();
                student.Age =Convert.ToInt32( reader["Age"]);
                students.Add(student);
            }
            con.Close();
            return students;
        }

        public Student GetStudent(int No)
        {
            List<Student> students = GetStudents();
            Student filteredStudent = (from student in students
                                       where student.No == No
                                       select student).First();
            if (filteredStudent != null)
            {
               
                return filteredStudent;
            }
            throw new Exception("student no is invalide");
        }

        public int AddStudent(Student student)
        {
            using SqlConnection con = new SqlConnection(constr);
            con.Open();

            SqlCommand command = new SqlCommand(
                @"INSERT INTO Student (Name, Address, Age, Email, IsEmailValidated)
          VALUES (@Name, @Address, @Age, @Email, @IsEmailValidated)", con);

            command.Parameters.AddWithValue("@Name", student.Name);
            command.Parameters.AddWithValue("@Address", student.Address);
            command.Parameters.AddWithValue("@Age", student.Age);
            command.Parameters.AddWithValue("@Email", student.Email);
            command.Parameters.AddWithValue("@IsEmailValidated", false);

            return command.ExecuteNonQuery();
        }


        public int UpdateStudent(Student student)
        {
            SqlConnection con = new SqlConnection(constr);
            con.Open();

            string queryFormate = "update Student set Name='{0}', Address='{1}', Age={2}, Email='{3}' where No={4}";
            string query = string.Format(queryFormate, student.Name
                , student.Address
                , student.Age
                , student.Email
                ,student.No);

            SqlCommand command = new SqlCommand(query, con);
            int rows = command.ExecuteNonQuery();
            con.Close();
            return rows;

        }

        public int DeleteStudent(int No)
        {
            SqlConnection con = new SqlConnection(constr);
            con.Open();
            SqlCommand command = new SqlCommand("delete from Student where No="+No, con);

            int rows = command.ExecuteNonQuery();
            con.Close();
            return rows;

        }
    }
}
