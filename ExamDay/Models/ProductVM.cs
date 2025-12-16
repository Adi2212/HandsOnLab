using Microsoft.Data.SqlClient;

namespace ExamDay.Models
{
    public class ProductVM
    {
        string connstr = "Data Source=(LocalDB)\\MSSQLLocalDB;Initial Catalog=EmpDB;Integrated Security=True;";

        public List<Product> GetProducts()
        {
            List<Product> products = new List<Product>();

            SqlConnection conn = new SqlConnection(connstr);   
            conn.Open();

            SqlCommand cmd = new SqlCommand("select * FROM Product", conn);
            SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                Product product = new Product();
                product.PId = Convert.ToInt32(reader["PId"]);
                product.PName = reader["PName"].ToString();
                product.PDesc = reader["PDesc"].ToString();
                product.PPrice = Convert.ToInt32(reader["PPrice"]);
                product.PQuantity = Convert.ToInt32(reader["PQuantity"]);

                products.Add(product);
            }
            conn.Close();

            return products;
        }

        public Product GetProduct(int PId)
        {
            List<Product> products = GetProducts();

            Product fiiterproduct =(from product in products
                              where product.PId==PId
                              select product).First();
            return fiiterproduct;
        }

        public int AddProduct(Product product)
        {
            using SqlConnection conn = new SqlConnection(connstr);
            conn.Open();

               string queryFormat = "INSERT INTO Product (PName, PDesc, PPrice, PQuantity) VALUES ('{0}', '{1}', {2}, {3})";

            string query = string.Format(queryFormat,
                                        product.PName,
                                        product.PDesc,
                                        product.PPrice,
                                        product.PQuantity);
            SqlCommand command = new SqlCommand(query, conn);
            int rows = command.ExecuteNonQuery();

            conn.Close();

            return rows;

        }


        public int UpdateProduct(Product product)
        {
            SqlConnection conn = new SqlConnection(connstr);
            conn.Open();

            string queryFormat = "update Product set PName='{0}', PDesc= '{1}', PPrice={2}, PQuantity={3} where PId={4}";

            string query = string.Format(queryFormat,
                                        product.PName,
                                        product.PDesc,
                                        product.PPrice,
                                        product.PQuantity,
                                        product.PId);
            SqlCommand command = new SqlCommand(query, conn);
            int rows = command.ExecuteNonQuery();

            conn.Close();

            return rows;

        }

        public int DeleteProduct(int PId)
        {

            SqlConnection conn = new SqlConnection(connstr);
            conn.Open();

            SqlCommand command = new SqlCommand("delete from Product where PId="+PId,conn);
            int rows = command.ExecuteNonQuery();
            conn.Close();
            return rows;
        }
    }
}
