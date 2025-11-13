using System.Data;

namespace Datacliente
{
    public class Customer
    {
        public string CustomerID { get; set; }
        public string CompanyName { get; set; }
        public string ContactName { get; set; }
        public string ContactTitle { get; set; }
        public string Address { get; set; }
        public string City { get; set; }
        public string Country { get; set; }
        public string Phone { get; set; }
        public string Fax { get; set; }
    }

    public interface IDataCliente
    {
        DataTable ObtenerClientes();
        int CrearCliente(Customer cliente);
        int ActualizarCliente(Customer cliente);
        int EliminarCliente(string customerID);
    }

    public class DataCliente : IDataCliente
    {
        public DataTable ObtenerClientes()
        {
            var table = new DataTable();
            table.Columns.Add("CustomerID", typeof(string));
            table.Columns.Add("CompanyName", typeof(string));
            table.Columns.Add("ContactName", typeof(string));
            table.Columns.Add("ContactTitle", typeof(string));
            table.Columns.Add("Address", typeof(string));
            table.Columns.Add("City", typeof(string));
            table.Columns.Add("Country", typeof(string));
            table.Columns.Add("Phone", typeof(string));
            table.Columns.Add("Fax", typeof(string));
            return table;
        }

        public int CrearCliente(Customer cliente)
        {
            return 1;
        }

        public int ActualizarCliente(Customer cliente)
        {
            return 1;
        }

        public int EliminarCliente(string customerID)
        {
            return 1;
        }
    }
}