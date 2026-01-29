using App.Domain.Common.Models;

namespace App.Domain.Customers;

public sealed class Customer : BaseAuditableEntity
{
    private Customer()
    {
    }

    private Customer(
        string term,
        string title,
        string firstName,
        string lastName,
        DateTime dateOfBirth,
        string mobile,
        string email,
        decimal amountRequired)
    {
        Term = term;
        Title = title;
        FirstName = firstName;
        LastName = lastName;
        DateOfBirth = dateOfBirth;
        Mobile = mobile;
        Email = email;
        AmountRequired = amountRequired;
    }

    public string Term { get; private set; } = string.Empty;
    public string Title { get; private set; } = string.Empty;
    public string FirstName { get; private set; } = string.Empty;
    public string LastName { get; private set; } = string.Empty;
    public DateTime DateOfBirth { get; private set; }
    public string Mobile { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public decimal AmountRequired { get; private set; }

    public static Customer Create(
        string term,
        string title,
        string firstName,
        string lastName,
        DateTime dateOfBirth,
        string mobile,
        string email,
        decimal amountRequired)
    {
        return new Customer(
            term,
            title,
            firstName,
            lastName,
            dateOfBirth,
            mobile,
            email,
            amountRequired);
    }
}
