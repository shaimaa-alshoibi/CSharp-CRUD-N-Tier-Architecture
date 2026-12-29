using CRUD_WithArch_NTier.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace CRUD_WithArch_NTier.DAL.Repositories.Interfaces
{
    public interface ICustomerRepository:IGenericRepository<Customer>
    {
        Customer? GetByEmail(string email);
        bool EmailExists(string email);
        Customer? GetByPhone(string phone);
        List<Customer> GetByName(string name);
        bool PhoneExists(string phone);

        //هذه الدوال مفيدة عندما نريد إحضار العميل مع بياناته المرتبطة.
        Customer? GetByIdWithOrders(int id);
        Customer? GetByIdWithCart(int id);
        Customer? GetByIdWithAddresses(int id);
        List<Address> GetCustomerAddresses(int customerId);
        List<Order> GetCustomerOrders(int customerId);
    }
}
