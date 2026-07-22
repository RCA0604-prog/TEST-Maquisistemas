using System;
using System.Collections.Generic;
using System.Text;
using SRP.Application.Commands.CreateProduct;
using SRP.Application.Commands.UpdateProduct;
using SRP.Application.Queries;
using SRP.Domain.Entities;

namespace SRP.Tests.Helpers
{
    public static class TestDataFactory
    {
        #region TestCreate

        public static CreateProductCommand ValidCreateProductCommand()
        {
            return new CreateProductCommand()
            {
                Name = "Producto de prueba validado",
                InitialStock = 50,
                Price = 85.50m,
                Description = "prueba para test unitario"
            };
        }

        public static CreateProductCommand InvalidCreateProductCommandByName()
        {
            return new CreateProductCommand()
            {
                Name = "",
                InitialStock = -5,
                Price = 0,
                Description = null
            };
        }

        public static CreateProductCommand InvalidCreateProductCommandByPrice()
        {
            return new CreateProductCommand()
            {
                Name = "Prueba invalida por precio",
                InitialStock = 50,
                Price = 0,
                Description = null
            };
        }

        public static CreateProductCommand InvalidCreateProductCommandByStock()
        {
            return new CreateProductCommand()
            {
                Name = "Prueba invalida por stock",
                InitialStock = -5,
                Price = 580.50m,
                Description = null
            };
        }

        #endregion TestCreate

        #region TestUpdate
        public static Product CreateProductToWork(int id, string name, string description, int status, int stock, decimal price)
        {
            var product = new Product(name, description, status, stock, price);

            product.SetIdForTesting(id);

            return product;
        }

        public static UpdateProductCommand ValidUpdateProductCommand()
        {
            return new UpdateProductCommand()
            {
                ProductId = 1,
                Name = "Producto de prueba validado",
                Stock = 50,
                Price = 85.50m,
                Description = "prueba para test unitario"
            };
        }

        public static UpdateProductCommand InvalidUpdateProductCommandById()
        {
            return new UpdateProductCommand()
            {
                ProductId = 999,  // ❌ ID que no existe
                Name = "Producto de prueba",
                Stock = 50,
                Price = 85.50m,
                Description = "prueba"
            };
        }

        public static UpdateProductCommand InvalidUpdateProductCommandByName()
        {
            return new UpdateProductCommand()
            {
                Name = "",
                Stock = -5,
                Price = 0,
                Description = null
            };
        }

        public static UpdateProductCommand InvalidUpdateProductCommandByPrice()
        {
            return new UpdateProductCommand()
            {
                Name = "Prueba invalida por precio",
                Stock = 50,
                Price = 0,
                Description = null
            };
        }

        public static UpdateProductCommand InvalidUpdateProductCommandByStock()
        {
            return new UpdateProductCommand()
            {
                Name = "Prueba invalida por stock",
                Stock = -5,
                Price = 580.50m,
                Description = null
            };
        }

        #endregion

    }
}