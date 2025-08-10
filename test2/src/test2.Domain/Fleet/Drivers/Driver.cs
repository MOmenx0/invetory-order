using System;
using Volo.Abp.Domain.Entities.Auditing;

namespace test2.Fleet.Drivers;

public class Driver : FullAuditedEntity<Guid>
{
    public string FullName { get; private set; }
    public string PhoneNumber { get; private set; }
    public LicenseInfo License { get; private set; }
    public DriverStatus Status { get; private set; }

    private Driver() { } //orm 

    public Driver(Guid id, string fullName, string phoneNumber, LicenseInfo license)
        : base(id)
    {
        SetPersonalInfo(fullName, phoneNumber);
        License = license ?? throw new ArgumentNullException(nameof(license));
        Status = DriverStatus.Available;
    }

    public void SetPersonalInfo(string fullName, string phoneNumber)
    {
        if (string.IsNullOrWhiteSpace(fullName))
            throw new ArgumentException("Full name is required", nameof(fullName));

        if (string.IsNullOrWhiteSpace(phoneNumber))
            throw new ArgumentException("Phone number is required", nameof(phoneNumber));

        FullName = fullName;
        PhoneNumber = phoneNumber;
    }
    public bool HasValidLicense()
    {
        return License != null && License.HasValidLicense();
    }
    public void ChangeStatus(DriverStatus status)
    {
        Status = status;
    }
}