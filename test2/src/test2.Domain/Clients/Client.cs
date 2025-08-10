using System;
using Volo.Abp.Domain.Entities.Auditing;

namespace test2.Clients;

public class Client : FullAuditedAggregateRoot<Guid>
{
    public string Name { get; private set; }
    public string Phone { get; private set; }
    public Address Address { get; private set; }

    private Client() { } // For ORM

    public Client(Guid id, string name, string phone, Address address)
        : base(id)
    {
        SetContact(name, phone);
        Address = address ?? throw new ArgumentNullException(nameof(address));
    }

    public void SetContact(string name, string phone)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Client name is required", nameof(name));

        if (string.IsNullOrWhiteSpace(phone))
            throw new ArgumentException("Phone number is required", nameof(phone));

        Name = name;
        Phone = phone;
    }
}
