using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System.Data;
using Negociocliente; 
using Datacliente;   

namespace Pruebasunitarias
{
    [TestClass]
    public class NegocioClienteTests
    {
        private Mock<Datacliente.IDataCliente> _mockDataCliente;
        private NegocioCliente _negocio;

        [TestInitialize]
        public void Setup()
        {
            _mockDataCliente = new Mock<Datacliente.IDataCliente>();
            _negocio = new NegocioCliente(_mockDataCliente.Object);
        }

        // --- PRUEBA 1  ---
        [TestMethod]
        public void ObtenerClientes_WhenDataExists_ReturnsClientList()
        {
            // Arrange
            var dtSimulado = new DataTable();
            dtSimulado.Columns.Add("CustomerID");
            dtSimulado.Rows.Add("ALFKI");
            _mockDataCliente.Setup(d => d.ObtenerClientes()).Returns(dtSimulado);

            // Act
            var result = _negocio.ObtenerClientes();

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(1, result.Rows.Count);
        }

        // --- PRUEBA 2  ---
        [TestMethod]
        public void CrearCliente_ValidCliente_ReturnsSuccess()
        {
            // Arrange
            var cliente = new Customer { CustomerID = "TEST1" };
            _mockDataCliente.Setup(d => d.CrearCliente(It.IsAny<Customer>())).Returns(1);

            // Act
            var result = _negocio.CrearCliente(cliente);

            // Assert
            Assert.AreEqual(1, result);
            _mockDataCliente.Verify(d => d.CrearCliente(cliente), Times.Once());
        }

        // --- PRUEBA 3 ---
        [TestMethod]
        public void ActualizarCliente_ValidCliente_ReturnsSuccess()
        {
            // Arrange
            var cliente = new Customer { CustomerID = "ALFKI" };
            _mockDataCliente.Setup(d => d.ActualizarCliente(It.IsAny<Customer>())).Returns(1); // Simula 1 fila actualizada

            // Act
            var result = _negocio.ActualizarCliente(cliente);

            // Assert
            Assert.AreEqual(1, result);
            _mockDataCliente.Verify(d => d.ActualizarCliente(cliente), Times.Once());
        }

        // --- PRUEBA 4 ---
        [TestMethod]
        public void EliminarCliente_ValidID_ReturnsSuccess()
        {
            // Arrange
            string customerID = "ALFKI";
            _mockDataCliente.Setup(d => d.EliminarCliente(It.IsAny<string>())).Returns(1); // Simula 1 fila eliminada

            // Act
            var result = _negocio.EliminarCliente(customerID);

            // Assert
            Assert.AreEqual(1, result);
            _mockDataCliente.Verify(d => d.EliminarCliente(customerID), Times.Once());
        }

        // --- PRUEBA 5  ---
        [TestMethod]
        public void CrearCliente_WhenDataLayerFails_ReturnsZero()
        {
            // Arrange
            var cliente = new Customer { CustomerID = "FAIL1" };
            // Configura el mock para que devuelva 0 (simulando 0 filas afectadas o error)
            _mockDataCliente.Setup(d => d.CrearCliente(It.IsAny<Customer>())).Returns(0);

            // Act
            var result = _negocio.CrearCliente(cliente);

            // Assert
            Assert.AreEqual(0, result); // Verifica que el 0 se propagó
        }

        // --- PRUEBA ---
        [TestMethod]
        public void ActualizarCliente_WhenDataLayerFails_ReturnsZero()
        {
            // Arrange
            var cliente = new Customer { CustomerID = "FAIL1" };
            // Configura el mock para que devuelva 0 (simulando 0 filas afectadas)
            _mockDataCliente.Setup(d => d.ActualizarCliente(It.IsAny<Customer>())).Returns(0);

            // Act
            var result = _negocio.ActualizarCliente(cliente);

            // Assert
            Assert.AreEqual(0, result); // Verifica que el 0 se propagó
        }
    }
}