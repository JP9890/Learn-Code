using System;
using System.Collections.Generic;
using System.Linq;

public class CustomerService
{
    private readonly IAppDbContext _context;

    public CustomerService(AppDbContext context)
    {
        _context = context;
    }

    public async List<Customer> SearchByCountry(string country)
    {
        return await _context.Customers
            .Where(c => c.Country.Contains(country))
            .OrderBy(c => c.CustomerID) 
            .ToList();
    }

    public async List<Customer> SearchByCompanyName(string companyName)
    {
        return  await _context.Customers
            .Where(c => c.CompanyName.Contains(companyName))
            .OrderBy(c => c.CustomerID) 
            .ToList();
    }

    public async List<Customer> SearchByContact(string contactName)
    {
        return await _context.Customers
            .Where(c => c.ContactName.Contains(contactName))
            .OrderBy(c => c.CustomerID)
            .ToList();
    }
}