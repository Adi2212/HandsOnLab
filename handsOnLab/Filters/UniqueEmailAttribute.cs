using System.ComponentModel.DataAnnotations;
using Microsoft.Data.SqlClient;

namespace handsOnLab.Filters
{
    public class UniqueEmailAttribute : ValidationAttribute
    {
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            string email = value?.ToString();
            if (string.IsNullOrEmpty(email))
                return ValidationResult.Success;//IF NULL OR EMPTY RETURN SUCCESS IT WILL CATCH BY IN BUILD ANNOTATIONS..

            string constr = "Data Source=(LocalDB)\\MSSQLLocalDB;Initial Catalog=EmpDB;Integrated Security=True;";

            using SqlConnection con = new SqlConnection(constr);
            con.Open();

            SqlCommand cmd = new SqlCommand(
                "SELECT COUNT(*) FROM Student WHERE Email = @Email", con);
            cmd.Parameters.AddWithValue("@Email", email);

            int count = (int)cmd.ExecuteScalar();

            if (count > 0)
            {
                return new ValidationResult("Email already exists");
            }

            return ValidationResult.Success;
        }
    }
}
