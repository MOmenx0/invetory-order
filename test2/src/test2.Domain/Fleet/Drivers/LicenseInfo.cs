using System;
using System.Collections.Generic;
using System.ComponentModel;
using Volo.Abp.Domain.Values;

namespace test2.Fleet.Drivers;

public class LicenseInfo : ValueObject
{
    public string LicenseNumber { get; private set; }
    public DateTime ExpiryDate { get; private set; }

    private LicenseInfo() { } //orm  

    public LicenseInfo(string licenseNumber, DateTime expiryDate)
    {
        if (string.IsNullOrWhiteSpace(licenseNumber))
            throw new ArgumentException("License number is required", nameof(licenseNumber));

        if (expiryDate <= DateTime.UtcNow)
            throw new ArgumentException("License must be valid in the future", nameof(expiryDate));

        LicenseNumber = licenseNumber;
        ExpiryDate = expiryDate;
    }
    
    public bool HasValidLicense()
    {
        return ExpiryDate > DateTime.UtcNow;
    }
    protected override IEnumerable<object> GetAtomicValues()
    {
        yield return LicenseNumber;
        yield return ExpiryDate;
    }
}
