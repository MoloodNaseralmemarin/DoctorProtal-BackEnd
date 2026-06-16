using DoctorPortal.Domain.Common;
using DoctorPortal.Domain.Entities.Blogs;
using System;
using System.Collections.Generic;
using System.Text;

namespace DoctorPortal.Domain.Interfaces
{
    public interface IBlogRepository:IGenericRepository<Blog>
    {
        Task<PagedResult<Blog>> GetPagedAsync(int pageNumber, int pageSize);
        Task<PagedResult<Blog>> GetActivePagedAsync(int pageNumber, int pageSize);
    }
}
