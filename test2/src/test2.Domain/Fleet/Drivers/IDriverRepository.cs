using System;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;

namespace test2.Fleet.Drivers;

public interface IDriverRepository : IRepository<Driver , Guid>
{
    Task<Driver> FindByLicenseNumberAsync(string licenseNumber);
}