using System;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;

namespace test2.Fleet.Trucks;

public interface ITruckRepository : IRepository<Truck,Guid>
{
    Task<Truck> FindByPlateNumberAsync(string plateNumber);
}