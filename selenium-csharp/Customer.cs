using System;
using System.Collections.Generic;
using System.Text;

namespace ParaBank.SeleniumTests;
public class Customer
{
    public string FirstName { get; } = "Fjolla";
    public string LastName { get; } = "Testing";
    public string Street { get; } = "Test Street 1";
    public string City { get; } = "Skopje";
    public string State { get; } = "MK";
    public string ZipCode { get; } = "1000";
    public string Ssn { get; } = "123456789";
    public string Username { get; } = "qa_" + Guid.NewGuid().ToString("N")[..10];
    public string Password { get; } = "Test1234";
}
