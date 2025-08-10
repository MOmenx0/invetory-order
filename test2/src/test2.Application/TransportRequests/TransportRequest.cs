using System;
using System.Threading.Tasks;
using test2.DTO;
using Volo.Abp;
using Volo.Abp.Uow;

namespace test2.TransportRequests;

public class TransportRequestAppService : test2AppService, ITransportRequestAppService
{
    private readonly ITransportRequestRepository _transportRequestRepository;
    private readonly IFleetDomainService _fleetDomainService;

    public TransportRequestAppService(
        ITransportRequestRepository transportRequestRepository,
        IFleetDomainService fleetDomainService)
    {
        _transportRequestRepository = transportRequestRepository;
        _fleetDomainService = fleetDomainService;
    }

    public async Task<Guid> CreateRequestAsync(CreateTransportRequestDto input)
    {
        var originLocation = new Location(input.Origin);
        var destinationLocation = new Location(input.Destination);
            var request = new TransportRequest(
            GuidGenerator.Create(),
            input.ClientId,
            originLocation,
            destinationLocation,
            input.RequestedDate
        );

        var (truck, driver) = await _fleetDomainService.AssignTruckAndDriverAsync(
            input.MaxVolumeCubicM,
            input.MaxWeightKg
        );

        request.AssignTruckAndDriver(truck.Id, driver.Id);

        await _transportRequestRepository.InsertAsync(request, autoSave: true);

        return request.Id;
    }
}

