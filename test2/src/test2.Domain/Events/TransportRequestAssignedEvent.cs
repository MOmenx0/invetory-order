using System;
using Volo.Abp.Domain.Entities.Events.Distributed;

namespace test2.Events;

public class TransportRequestAssignedEvent : EtoBase
{
    public Guid TransportRequestId { get; private set ; }
    public Guid TruckId { get; private set ; }
    public Guid DriverId { get; private set; }

    public TransportRequestAssignedEvent(Guid transportRequestId, Guid truckId, Guid driverId)
    {
        TransportRequestId = transportRequestId;
        TruckId = truckId;
        DriverId = driverId;
    }
}