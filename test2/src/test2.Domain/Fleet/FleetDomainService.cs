using System;
using System.Linq;
using System.Threading.Tasks;
using test2.Fleet.Drivers;
using test2.Fleet.Trucks;
using Volo.Abp;
using Volo.Abp.Domain.Services;

namespace test2.Fleet;

public class FleetDomainService : DomainService
{
    private readonly ITruckRepository _truckRepository;
    private readonly IDriverRepository _driverRepository;

    public FleetDomainService(
        ITruckRepository truckRepository,
        IDriverRepository driverRepository)
    {
        _truckRepository = truckRepository;
        _driverRepository = driverRepository;
    }

    public async Task<(Truck truck, Driver driver)> AssignTruckAndDriverAsync(decimal MaxVolumeCubicM , decimal MaxWeightKg)
    {
        var availableTruck = (await _truckRepository.GetListAsync())
            .Where(t => t.Status == TruckStatus.Available && t.Capacity.MaxWeightKg >= MaxWeightKg && t.Capacity.MaxVolumeCubicM >= MaxVolumeCubicM)
            .OrderBy(t => t.Capacity)
            .FirstOrDefault();

        if (availableTruck == null)
            throw new BusinessException("No suitable truck available");

        var availableDriver = (await _driverRepository.GetListAsync())
            .Where(d => d.Status == DriverStatus.Available && d.HasValidLicense())
            .FirstOrDefault();

        if (availableDriver == null)    
            throw new BusinessException("No available driver with a valid license");

        availableTruck.ChangeStatus(TruckStatus.OnTrip);
        availableDriver.ChangeStatus(DriverStatus.OnTrip);

        return (availableTruck, availableDriver);
    }
}
