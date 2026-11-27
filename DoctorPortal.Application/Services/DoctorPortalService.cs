using DoctorPortal.Application.DTOs;
using DoctorPortal.Domain.Common;
using DoctorPortal.Domain.Interfaces;

namespace DoctorPortal.Application.Services
{
    public class DoctorPortalService : IDoctorPortalService
    {
        private readonly IDoctorPortalRepository _profiles;

        public DoctorPortalService(IDoctorPortalRepository profiles)
        {
            _profiles = profiles;
        }

        public async Task<DoctorProfileDto?> GetProfileAsync()
        {
            var profile = await _profiles.GetSingleAsync();
            return profile is null ? null : Map(profile);
        }

        /// <summary>
        /// Updates the existing profile only. Never creates a second record:
        /// when no profile exists a 404 is returned.
        /// </summary>
        public async Task<DoctorProfileDto> UpdateAsync(UpdateDoctorProfileDto dto)
        {
            var profile = await _profiles.GetSingleAsync()
                ?? throw new NotFoundException("Doctor profile not found.");

            profile.FullName = dto.FullName.Trim();
            profile.ClinicInfo = dto.ClinicInfo.Trim();

            _profiles.Update(profile);
            await _profiles.SaveChangesAsync();

            return Map(profile);
        }

        public async Task<DoctorProfileDto> SetImageAsync(string imageUrl)
        {
            var profile = await _profiles.GetSingleAsync()
                ?? throw new NotFoundException("Doctor profile not found.");

            profile.ImageUrl = imageUrl;

            _profiles.Update(profile);
            await _profiles.SaveChangesAsync();

            return Map(profile);
        }

        private static DoctorProfileDto Map(DocPortal.Domain.Entities.Doctors.DoctorProfile profile) => new()
        {
            FullName = profile.FullName,
            ClinicInfo = profile.ClinicInfo,
            ImageUrl = profile.ImageUrl
        };
    }
}
