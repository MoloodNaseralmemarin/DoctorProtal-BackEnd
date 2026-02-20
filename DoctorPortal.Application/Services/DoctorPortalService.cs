using DocPortal.Domain.Entities.Doctors;
using DoctorPortal.Application.DTOs;
using DoctorPortal.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace DoctorPortal.Application.Services
{
    public class DoctorPortalService : IDoctorPortalService
    {
        private IDoctorPortalRepository _doctorPortalRepository;
        public DoctorPortalService(IDoctorPortalRepository doctorPortalRepository)
        {
            _doctorPortalRepository = doctorPortalRepository;
        }
        public async Task<DoctorProfileDto> GetAsync()
        {
            var banner = await _doctorPortalRepository.GetFirstAsync();
            if (banner == null) return null;

            return new DoctorProfileDto
            {
                FullName = banner.FullName,
                ClinicInfo = banner.ClinicInfo,
            };
        }


        public async Task UpdateAsync(DoctorProfileDto dto)
        {
            var profile = await _doctorPortalRepository.GetFirstAsync();
            if (profile == null)
                throw new Exception("Profile not found");

            profile.FullName = dto.FullName;
            profile.ClinicInfo = dto.ClinicInfo;
            profile.UpdatedAt = DateTime.UtcNow;

            await _doctorPortalRepository.SaveChangesAsync();
        }
    }
}
