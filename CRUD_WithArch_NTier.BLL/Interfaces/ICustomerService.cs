using CRUD_WithArch_NTier.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace CRUD_WithArch_NTier.BLL.Interfaces
{
    public interface ICustomerService
    {

        // Registration & Authentication
        void RegisterCustomer(Customer customer);
        bool LoginCustomer(string email, string password);

        // Customer Information
        Customer? GetCustomerById(int id);
        Customer? GetCustomerByEmail(string email);
        List<Customer> GetAllCustomers();
        List<Customer> GetCustomersByName(string name);

        // Customer Profile
        void UpdateCustomerProfile(Customer customer);
        void DeleteCustomer(int id);

        // Customer Related Data
        Customer? GetCustomerWithAddresses(int id);
        Customer? GetCustomerWithCart(int id);
        Customer? GetCustomerOrders(int customerId);

    }
}
