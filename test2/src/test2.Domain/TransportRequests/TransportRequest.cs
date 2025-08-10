using System;
using test2.Events;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;

namespace test2.TransportRequests;

public class TransportRequest : FullAuditedAggregateRoot<Guid>
{
        public Guid ClientId { get; private set; }
        public Location PickupLocation { get; private set; }
        public Location DeliveryLocation { get; private set; }
        public double RequiredCapacity { get; private set; }

        public Guid? AssignedTruckId { get; private set; }
        public Guid? AssignedDriverId { get; private set; }

        public TransportRequestStatus Status { get; private set; }

        private TransportRequest() { } //orm  

        public TransportRequest(
            Guid id,
            Guid clientId,
            Location pickupLocation,    
            Location deliveryLocation,
            TruckCapacity requiredCapacity)
            : base(id)
        {
            ClientId = clientId;
            PickupLocation = pickupLocation;
            DeliveryLocation = deliveryLocation;
            RequiredCapacity = requiredCapacity;
            Status = TransportRequestStatus.Pending;
        }

        public void AssignTruckAndDriver(Guid truckId, Guid driverId)
        {
            if (Status != TransportRequestStatus.Pending)
                throw new BusinessException("TransportRequest must be in Pending status to assign");

            AssignedTruckId = truckId;
            AssignedDriverId = driverId;
            Status = TransportRequestStatus.Assigned;

            AddDistributedEvent(new TransportRequestAssignedEvent(Id, truckId, driverId));
        }

        public void MarkInProgress()
        {
            if (Status != TransportRequestStatus.Assigned)
                throw new BusinessException("Cannot start request that is not assigned");

            Status = TransportRequestStatus.InProgress;
        }

        public void MarkCompleted()
        {
            if (Status != TransportRequestStatus.InProgress)
                throw new BusinessException("Cannot complete request that is not in progress");

            Status = TransportRequestStatus.Completed;
        }

        public void Cancel()
        {
            if (Status == TransportRequestStatus.Completed)
                throw new BusinessException("Cannot cancel completed request");

            Status = TransportRequestStatus.Cancelled;
        }
}
