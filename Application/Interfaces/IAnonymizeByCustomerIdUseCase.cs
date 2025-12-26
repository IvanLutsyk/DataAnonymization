using DataAnonymization.Application.DTOs;
using System;
using System.Threading.Tasks;

namespace DataAnonymization.Application.UseCases
{
    public interface IAnonymizeByCustomerIdUseCase 
    {
        Task<AnonymizeResponse> ExecuteAsync(Guid customerId);
    }
}