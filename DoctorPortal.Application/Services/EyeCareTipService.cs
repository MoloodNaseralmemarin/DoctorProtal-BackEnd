using DoctorPortal.Domain.Common;
using DoctorPortal.Domain.Entities.EyeCareTips;
using DoctorPortal.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace DoctorPortal.Application.Services
{
    public class EyeCareTipService: IEyeCareTipService
    {
        private readonly IEyeCareTipRepository _eyeCareTipRepository;

        public EyeCareTipService(IEyeCareTipRepository eyeCareTipRepository)
        {
            _eyeCareTipRepository = eyeCareTipRepository;
        }

        public async Task<IEnumerable<EyeCareTip>> GetAllAsync()
        {
            return await _eyeCareTipRepository.GetAllAsync();
        }

        public async Task<EyeCareTip> GetByIdAsync(int id)
        {
            return await _eyeCareTipRepository.GetByIdAsync(id);
        }

        public async Task<IEnumerable<EyeCareTip>> GetActiveAsync()
        {
            return _eyeCareTipRepository
                .GetQuery()
                .Where(x => x.IsActive)
                .AsEnumerable();
        }

        public async Task<int> CreateAsync(EyeCareTip model)
        {
            await _eyeCareTipRepository.AddAsync(model);
            await _eyeCareTipRepository.SaveChangesAsync();
            return model.Id;
        }

        public async Task UpdateAsync(int id, EyeCareTip model)
        {
            var entity = await _eyeCareTipRepository.GetByIdAsync(id);
            if (entity == null)
                throw new Exception("EyeCareTip not found");

            entity.Title = model.Title;
            entity.Description = model.Description;
            entity.IsActive = model.IsActive;

            _eyeCareTipRepository.Update(entity);
            await _eyeCareTipRepository.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _eyeCareTipRepository.GetByIdAsync(id);
            if (entity == null)
                throw new Exception("EyeCareTip not found");

            _eyeCareTipRepository.Remove(entity);
            await _eyeCareTipRepository.SaveChangesAsync();
        }

        public async Task<PagedResult<EyeCareTip>> GetPagedAsync(int pageNumber, int pageSize)
        {
            return await _eyeCareTipRepository.GetPagedAsync(pageNumber, pageSize);
        }
    }
}
