using System.Data;
using Datacliente;

namespace Negociocliente
{
    public class NegocioCliente
    {
        // La interfaz debe ser del namespace Datacliente
        private readonly Datacliente.IDataCliente _dataCliente;

        // Constructor que acepta IDataCliente (para pruebas)
        public NegocioCliente(Datacliente.IDataCliente dataCliente)
        {
            _dataCliente = dataCliente;
        }

        // Constructor sin parámetros (para el formulario)
        public NegocioCliente() : this(new Datacliente.DataCliente())
        {
        }

        public DataTable ObtenerClientes()
        {
            if (_dataCliente != null)
                return _dataCliente.ObtenerClientes();

            // Implementación temporal (si falla el mock)
            return new DataTable();
        }

        public int CrearCliente(Customer cliente)
        {
            if (_dataCliente != null)
                return _dataCliente.CrearCliente(cliente);
            return 1;
        }

        // --- MÉTODO NUEVO ---
        public int ActualizarCliente(Customer cliente)
        {
            if (_dataCliente != null)
                return _dataCliente.ActualizarCliente(cliente);
            return 1;
        }

        // --- MÉTODO NUEVO ---
        public int EliminarCliente(string customerID)
        {
            if (_dataCliente != null)
                return _dataCliente.EliminarCliente(customerID);
            return 1;
        }

        // Este método parece duplicado, pero lo mantenemos por si se usa en otro lado
        public int CrearCliente(Customer cliente, IDataCliente dataCliente)
        {
            return dataCliente.CrearCliente(cliente);
        }
    }
}