using DoctorPortal.Domain.Common;
using DoctorPortal.Domain.Entities.EyeCareTips;
using DoctorPortal.Domain.Entities.GalleryImages;
using System;
using System.Collections.Generic;
using System.Text;

namespace DoctorPortal.Application.Services
{
    public interface IEyeCareTipService
    {
        Task<IEnumerable<EyeCareTip>> GetAllAsync();
        
        Task<IEnumerable<EyeCareTip>> GetActiveAsync();
        Task<int> CreateAsync(EyeCareTip model);
        Task UpdateAsync(int id, EyeCareTip model);
        Task DeleteAsync(int id);


        Task<PagedResult<EyeCareTip>> GetPagedAsync(int pageNumber, int pageSize);

        Task<EyeCareTip> GetByIdAsync(int id);
    }
}
