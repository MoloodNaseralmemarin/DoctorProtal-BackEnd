using DoctorPortal.Application.DTOs;

namespace DoctorPortal.Application.Services
{
    public interface IFooterService
    {
        /// <summary>Published footer for the public site, or null.</summary>
        Task<FooterDto?> GetFooterAsync();

        /// <summary>Full footer for the admin panel (includes soft-deleted children).</summary>
        Task<FooterAdminDto?> GetAdminAsync();

        Task<FooterAdminDto> CreateAsync(UpdateFooterDto dto);
        Task<FooterAdminDto> UpdateAsync(UpdateFooterDto dto);
        Task<FooterAdminDto> SetLogoAsync(string? logoUrl);
        Task DeleteAsync();
        Task<FooterAdminDto> RestoreAsync();

        Task<FooterAdminDto> AddAddressLineAsync(UpsertFooterAddressLineDto dto);
        Task<FooterAdminDto> UpdateAddressLineAsync(int id, UpsertFooterAddressLineDto dto);
        Task<FooterAdminDto> DeleteAddressLineAsync(int id);
        Task<FooterAdminDto> RestoreAddressLineAsync(int id);

        Task<FooterAdminDto> AddServiceAsync(UpsertFooterServiceDto dto);
        Task<FooterAdminDto> UpdateServiceAsync(int id, UpsertFooterServiceDto dto);
        Task<FooterAdminDto> DeleteServiceAsync(int id);
        Task<FooterAdminDto> RestoreServiceAsync(int id);

        Task<FooterAdminDto> AddSocialAsync(UpsertFooterSocialDto dto);
        Task<FooterAdminDto> UpdateSocialAsync(int id, UpsertFooterSocialDto dto);
        Task<FooterAdminDto> DeleteSocialAsync(int id);
        Task<FooterAdminDto> RestoreSocialAsync(int id);

        Task<FooterAdminDto> AddLinkAsync(UpsertFooterLinkDto dto);
        Task<FooterAdminDto> UpdateLinkAsync(int id, UpsertFooterLinkDto dto);
        Task<FooterAdminDto> DeleteLinkAsync(int id);
        Task<FooterAdminDto> RestoreLinkAsync(int id);
    }
}
