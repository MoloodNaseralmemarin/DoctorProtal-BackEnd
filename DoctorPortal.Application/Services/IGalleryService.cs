using DoctorPortal.Domain.Common;
using DoctorPortal.Domain.Entities.GalleryImages;
using System;
using System.Collections.Generic;
using System.Text;

namespace DoctorPortal.Application.Services
{
    public interface IGalleryService
    {
        Task<PagedResult<GalleryImage>> GetPagedAsync(int pageNumber, int pageSize);
    }
}
