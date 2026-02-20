using DoctorPortal.Domain.Entities.EyeCareTips;
using System;
using System.Collections.Generic;
using System.Text;

namespace DoctorPortal.Application.Services
{
    public interface IEyeCareTipService
    {
        Task<IEnumerable<EyeCareTip>> GetAllAsync();
        Task<EyeCareTip?> GetByIdAsync(int id);
        Task<IEnumerable<EyeCareTip>> GetActiveAsync();
        Task<int> CreateAsync(EyeCareTip model);
        Task UpdateAsync(int id, EyeCareTip model);
        Task DeleteAsync(int id);
    }
}
