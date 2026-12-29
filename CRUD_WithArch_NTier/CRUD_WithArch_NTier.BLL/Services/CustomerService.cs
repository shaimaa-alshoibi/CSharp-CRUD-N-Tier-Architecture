using CRUD_WithArch_NTier.BLL.Interfaces;
using CRUD_WithArch_NTier.DAL.Repositories.Interfaces;
using CRUD_WithArch_NTier.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace CRUD_WithArch_NTier.BLL.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly ICustomerRepository _customerRepository;

        public CustomerService(ICustomerRepository customerRepository)
        {
            _customerRepository = customerRepository;
        }
        public void DeleteCustomer(int id)
        {
            _customerRepository.Delete(id);
        }

        public List<Customer> GetAllCustomers()
        {
            return _customerRepository.GetAll();
        }

        public Customer? GetCustomerByEmail(string email)
        {
            return _customerRepository.GetByEmail(email);
        }

        public Customer? GetCustomerById(int id)
        {
            return _customerRepository.GetById(id);
        }

        public Customer? GetCustomerOrders(int customerId)
        {
            return _customerRepository.GetByIdWithOrders(customerId);
        }

        public List<Customer> GetCustomersByName(string name)
        {
            return _customerRepository.GetByName(name);
        }

        public Customer? GetCustomerWithAddresses(int id)
        {
            return _customerRepository.GetByIdWithAddresses(id);
        }

        public Customer? GetCustomerWithCart(int id)
        {
            return _customerRepository.GetByIdWithCart(id);
        }

        public bool LoginCustomer(string email, string password)
        {
            var res = _customerRepository.GetByEmail(email);
            if(res == null)
            {
                return false;
            }
            return res.PasswordHash == password;
        }

        public void RegisterCustomer(Customer customer)
        {
            var existingCustomer = _customerRepository.GetByEmail(customer.Email);
            if (existingCustomer != null)
                throw new Exception("Email already exists.");

            _customerRepository.Add(customer);

        }

        public void UpdateCustomerProfile(Customer customer)
        {
            var existingCustomer = _customerRepository.GetById(customer.Id);


            if (existingCustomer == null)
                throw new Exception("Customer not found.");

            existingCustomer.FullName = customer.FullName;
            existingCustomer.Email = customer.Email;

            _customerRepository.Update(existingCustomer);
        }
    }
}
