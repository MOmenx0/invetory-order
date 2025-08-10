using System;
using Volo.Abp.Domain.Repositories;

namespace test2.TransportRequests;

public interface ITransportRequestRepository : IRepository< TransportRequest , Guid>
{
    
}   