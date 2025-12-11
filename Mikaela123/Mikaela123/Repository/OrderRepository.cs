using System.Collections.Generic;
using MySql.Data.MySqlClient;
using Mikaela123.Interface;
using Mikaela123.Model;
using Mikaela123.DataCon;

namespace Mikaela123.Repository
{
    public class OrderRepository : IOrderRepository
    {
        public void AddOrder(OrderModel order)
        {
            using (MySqlConnection conn = DbConnection.GetConnection())
            {
                conn.Open();
                string query = "INSERT INTO orders(name, food, quantity, price) VALUES(@name, @food, @quantity, @price)";

                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@name", order.Name);
                cmd.Parameters.AddWithValue("@food", order.Food);
                cmd.Parameters.AddWithValue("@quantity", order.Quantity);
                cmd.Parameters.AddWithValue("@price", order.Price);

                cmd.ExecuteNonQuery();
            }
        }

        public void UpdateOrder(OrderModel order)
        {
            using (MySqlConnection conn = DbConnection.GetConnection())
            {
                conn.Open();
                string query = "UPDATE orders SET name=@name, food=@food, quantity=@quantity, price=@price WHERE id=@id";

                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@name", order.Name);
                cmd.Parameters.AddWithValue("@food", order.Food);
                cmd.Parameters.AddWithValue("@quantity", order.Quantity);
                cmd.Parameters.AddWithValue("@price", order.Price);
                cmd.Parameters.AddWithValue("@id", order.Id);

                cmd.ExecuteNonQuery();
            }
        }

        public void DeleteOrder(int id)
        {
            using (MySqlConnection conn = DbConnection.GetConnection())
            {
                conn.Open();
                string query = "DELETE FROM orders WHERE id=@id";

                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", id);

                cmd.ExecuteNonQuery();
            }
        }

        public List<OrderModel> GetAllOrders()
        {
            List<OrderModel> list = new List<OrderModel>();

            using (MySqlConnection conn = DbConnection.GetConnection())
            {
                conn.Open();
                string query = "SELECT * FROM orders";

                MySqlCommand cmd = new MySqlCommand(query, conn);
                MySqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    list.Add(new OrderModel
                    {
                        Id = reader.GetInt32("id"),
                        Name = reader.GetString("name"),
                        Food = reader.GetString("food"),
                        Quantity = reader.GetInt32("quantity"),
                        Price = reader.GetDecimal("price")
                    });
                }
            }

            return list;
        }
    }
}
