using System;
using System.Collections.Generic;
using Volo.Abp.Domain.Values;

namespace test2;

public sealed class Address : ValueObject
{
    public string City { get; private set; }
    public string Street { get; private set; }
    public string PostalCode { get; private set; }

    private Address() { } // For ORM

    public Address(string city, string street, string postalCode)
    {
        if (string.IsNullOrWhiteSpace(city))
            throw new ArgumentException("City is required", nameof(city));

        if (string.IsNullOrWhiteSpace(street))
            throw new ArgumentException("Street is required", nameof(street));

        City = city;
        Street = street;
        PostalCode = postalCode;
    }

    protected override IEnumerable<object> GetAtomicValues()
    {
        yield return City;
        yield return Street;
        yield return PostalCode;
    }
}
