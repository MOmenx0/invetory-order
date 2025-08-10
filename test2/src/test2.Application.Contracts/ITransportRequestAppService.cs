using System;
using System.Threading.Tasks;
using test2.DTO;
using Volo.Abp.Application.Services;

namespace test2;

public interface ITransportRequestAppService : IApplicationService
{
    Task<Guid> CreateRequestAsync(CreateTransportRequestDto input);
}