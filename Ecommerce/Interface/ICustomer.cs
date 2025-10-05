using Ecommerce.Dto;
using Ecommerce.models;

namespace Ecommerce.Interface
{
    public interface ICustomer
    {
        public Task<List<Customer>> GetAll();
        public Task<Customer> GetById(int id);

        public Task addCustomer(CreateCustomerDto customer);
        public Task updateCustomer(CreateCustomerDto customer,int id);
        public Task DeleteCustomer(int id);
    }
}
