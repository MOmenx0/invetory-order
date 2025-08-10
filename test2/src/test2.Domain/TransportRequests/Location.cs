using System.Collections.Generic;
using Volo.Abp.Domain.Values;

namespace test2.TransportRequests;

public class Location :ValueObject
{
    
    public string Address { get; private set; }

    private Location() { }

    public Location(string address)
    {
        Address = address;
    }
    

    protected override IEnumerable<object> GetAtomicValues()
    {
        yield return Address;
    }
}