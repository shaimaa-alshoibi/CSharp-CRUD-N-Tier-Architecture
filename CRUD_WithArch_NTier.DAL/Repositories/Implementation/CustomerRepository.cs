using CRUD_WithArch_NTier.DAL.Context;
using CRUD_WithArch_NTier.DAL.Repositories.Interfaces;
using CRUD_WithArch_NTier.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace CRUD_WithArch_NTier.DAL.Repositories.Implementation
{
    public class CustomerRepository : GenericRepository<Customer>, ICustomerRepository
    {
        private readonly AppDbContext _context;
        public CustomerRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }

        public bool EmailExists(string email)
        {
           return _context.Set<Customer>()
                .Any(c => c.Email == email);
        }

        public Customer? GetByEmail(string email)
        {
            return _context.Set<Customer>()
                .FirstOrDefault(c => c.Email == email);
        }

        public Customer? GetByIdWithAddresses(int id)
        {
            return _context.Set<Customer>()
                .Include(c => c.Addresses)
                .FirstOrDefault(c => c.Id == id);
        }
        public List<Address> GetCustomerAddresses(int customerId)
        {
            return _context.Set<Customer>()
                .Where(c => c.Id == customerId)
                .SelectMany(c => c.Addresses)
                .ToList();
        }

        public Customer? GetByIdWithCart(int id)
        {
            return _context.Set<Customer>()
                .Include(c => c.Cart)
                .FirstOrDefault(c => c.Id == id);
        }

        public Customer? GetByIdWithOrders(int id)
        {
            return _context.Set<Customer>()
                .Include(c => c.Orders)
                .FirstOrDefault(c => c.Id == id);
        }
        public List<Order> GetCustomerOrders(int customerId)
        {
            return _context.Set<Customer>()
                .Where(c => c.Id == customerId)
                .SelectMany(c => c.Orders)
                .ToList();
        }
        public List<Customer> GetByName(string name)
        {
            return _context.Set<Customer>()
                .Where(c => c.FullName.Contains(name))
                .ToList();          
        }

        public Customer? GetByPhone(string phone)
        {
            return _context.Set<Customer>()
                 .FirstOrDefault(c => c.Phone == phone);
        }

        public bool PhoneExists(string phone)
        {
            return _context.Set<Customer>()
             .Any(c => c.Phone == phone);
        }
    }
}
