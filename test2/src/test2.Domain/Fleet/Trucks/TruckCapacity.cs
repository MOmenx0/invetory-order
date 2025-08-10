using System;
using System.Collections.Generic;
using Volo.Abp.Domain.Values;

namespace test2.Fleet.Trucks;

public class TruckCapacity : ValueObject
{
    public decimal MaxWeightKg { get; private set; }
    public decimal MaxVolumeCubicM { get; private set; }

    private TruckCapacity() { } // ORM

    public TruckCapacity(decimal maxWeightKg, decimal maxVolumeCubicM)
    {
        if (maxWeightKg <= 0)
            throw new ArgumentException("Max weight must be greater than 0", nameof(maxWeightKg));

        if (maxVolumeCubicM <= 0)
            throw new ArgumentException("Max volume must be greater than 0", nameof(maxVolumeCubicM));

        MaxWeightKg = maxWeightKg;
        MaxVolumeCubicM = maxVolumeCubicM;
    }
    

    protected override IEnumerable<object> GetAtomicValues()
    {
        yield return MaxWeightKg;
        yield return MaxVolumeCubicM;
    }
}