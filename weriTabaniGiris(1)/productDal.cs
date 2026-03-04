using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace weriTabaniGiris_1_
{

    public class productDal
    {
        SqlConnection _connection = new SqlConnection(@"server=(localdb)\mssqllocaldb;initial catalog=ETrade;integrated security=true");

            /*public List<product> GetAll()
             {
                 
                 if (_connection.State==ConnectionState.Closed)
                 {
                     _connection.Open();
                 }
                 SqlCommand command = new SqlCommand("Select * from Products",_connection);

                 SqlDataReader reader = command.ExecuteReader(); 



             }*/
            public void connectionControl()
        {
            if (_connection.State == ConnectionState.Closed)
            {
                _connection.Open();
            }
        }
        public DataTable GetAll2()
        {
            connectionControl();
           
            SqlCommand command = new SqlCommand("Select * from Products ", _connection);

            SqlDataReader reader = command.ExecuteReader();
            DataTable dataTable = new DataTable();
            dataTable.Load(reader);
            reader.Close();
            _connection.Close();
            return dataTable;

        }
        public void Add(product product)
        {
            connectionControl();
            SqlCommand command = new SqlCommand("Insert into urunler(Name,UnitPrice,StockAmount) values(@name,@unitPrice,@stockAmount)",_connection);

            command.Parameters.AddWithValue("@name",product.name);

            command.Parameters.AddWithValue("@unitPrice", product.UnitPrice);
            command.Parameters.AddWithValue("@StockAmount", product.StockAmount);
            command.ExecuteNonQuery();
            _connection.Close();
        }
        public void Update(product product)
        {
            connectionControl();
            SqlCommand command = new SqlCommand(
                "Update urunler set Name=@Name ,UnitPrice=@UnitPrice,StockAmount=@StockAmount where Id=@Id", _connection);

            command.Parameters.AddWithValue("@name", product.name);

            command.Parameters.AddWithValue("@unitPrice", product.UnitPrice);
            command.Parameters.AddWithValue("@StockAmount", product.StockAmount);
            command.Parameters.AddWithValue("@Id",product.Id);
            command.ExecuteNonQuery();
            _connection.Close();
        }
        public void Delete(int Id)
        {
            connectionControl();
            SqlCommand command = new SqlCommand(
                "Delete from urunler where Id=@Id", _connection);

            command.Parameters.AddWithValue("@Id", Id);
            command.ExecuteNonQuery();
            _connection.Close();
        }
    }
}
