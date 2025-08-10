using System;
using Volo.Abp.Domain.Entities.Auditing;

namespace test2.Fleet.Trucks;

public class Truck : FullAuditedAggregateRoot<Guid>
{
    public string PlateNumber { get; private set; }
    public string Model { get; private set; }
    public TruckCapacity Capacity { get; private set; }
    public TruckStatus Status { get; private set; }

    private Truck() { } // ORM

    public Truck(Guid id, string plateNumber, string model, TruckCapacity capacity)
        : base(id)
    {
        SetBasicInfo(plateNumber, model);
        Capacity = capacity ?? throw new ArgumentNullException(nameof(capacity));
        Status = TruckStatus.Available;
    }

    public void SetBasicInfo(string plateNumber, string model)
    {
        if (string.IsNullOrWhiteSpace(plateNumber))
            throw new ArgumentException("Plate number is required", nameof(plateNumber));

        if (string.IsNullOrWhiteSpace(model))
            throw new ArgumentException("Model is required", nameof(model));

        PlateNumber = plateNumber;
        Model = model;
    }

    public void ChangeStatus(TruckStatus status)
    {
        Status = status; 
    }

}
