using Ecommerce.Dto;
using Ecommerce.Interface;
using Ecommerce.models;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.Repo
{
    public class CustomerRepo:ICustomer
    {
        private readonly AppDbContext _db;
        public CustomerRepo(AppDbContext db)
        {
            _db = db;
        }

        public async Task addCustomer(CreateCustomerDto customer)
        {
           Customer customer1 = new Customer 
           {
           
            Name = customer.Name,
 EmailAddress = customer.EmailAddress,
 PhoneNumber = customer.PhoneNumber,
  Password=customer.passeword,
  ConfirmPassword=customer.confirmpass,

           
           };
          await  _db.Customers.AddAsync(customer1);
          await  _db.SaveChangesAsync();
        }

        public async Task DeleteCustomer(int id)
        {
            var r = _db.Customers.Find(id);
            if (r != null) 
            {
            _db.Customers.Remove(r);
            await  _db.SaveChangesAsync();
            } 
        }

        public async Task<List<Customer>> GetAll()
        {
            var r =await _db.Customers.ToListAsync();
            return r;
        }

        public async Task<Customer> GetById(int id)
        {
            return  await _db.Customers.FindAsync(id);
        }

       

        public async Task updateCustomer(CreateCustomerDto customer, int id)
        {
            var r = _db.Customers.Find(id);
            if (r != null) 
            {
            r.Name = customer.Name;
                r.EmailAddress = customer.EmailAddress;
                r.PhoneNumber = customer.PhoneNumber;
                r.Password = customer.passeword;
                r.ConfirmPassword = customer.passeword;
                _db.Customers.Update(r);
                _db.SaveChanges();
            
            }
        }
    }
}
