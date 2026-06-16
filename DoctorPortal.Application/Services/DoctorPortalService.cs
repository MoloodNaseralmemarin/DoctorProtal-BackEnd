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
        public async Task<DoctorProfileDto> GetProfileAsync()
        {
            var profile = await _doctorPortalRepository.GetSingleAsync();
            if (profile is null)
                return null;

            return new DoctorProfileDto
            {
                FullName = profile.FullName,
                ClinicInfo = profile.ClinicInfo,
                ImageUrl=profile.ImageUrl
                
            };
        }


        public async Task UpdateAsync(DoctorProfileDto dto)
        {
            var profile = await _doctorPortalRepository.GetSingleAsync();
            if (profile == null)
                throw new Exception("Profile not found");

            profile.FullName = dto.FullName;
            profile.ClinicInfo = dto.ClinicInfo;
            profile.UpdatedAt = DateTime.UtcNow;

            await _doctorPortalRepository.SaveChangesAsync();
        }
    }
}
