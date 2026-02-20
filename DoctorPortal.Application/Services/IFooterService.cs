using DoctorPortal.Application.DTOs;

namespace DoctorPortal.Application.Services
{
    public interface IFooterService
    {
        Task<FooterDto> GetFooterAsync();
    }
}
