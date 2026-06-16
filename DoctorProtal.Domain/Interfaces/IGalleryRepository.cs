using DoctorPortal.Domain.Entities.GalleryImages;
using DoctorPortal.Domain.Common;

namespace DoctorPortal.Domain.Interfaces
{
    public interface IGalleryRepository: IGenericRepository<GalleryImage>
    {
        Task<PagedResult<GalleryImage>> GetPagedAsync(int pageNumber, int pageSize);
    }
}
