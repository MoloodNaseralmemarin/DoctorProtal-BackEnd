using DoctorPortal.Application.DTOs;
using DoctorPortal.Domain.Common;
using DoctorPortal.Domain.Entities.Blogs;
using DoctorPortal.Domain.Entities.EyeCareTips;
using DoctorPortal.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace DoctorPortal.Application.Services
{
    public class BlogService:IBlogService
    {
        private readonly IBlogRepository _blogRepository;

        public BlogService(IBlogRepository blogRepository)
        {
            _blogRepository = blogRepository;
        }

        public async Task<IEnumerable<Blog>> GetAllAsync()
        {
            return await _blogRepository.GetAllAsync();
        }

        public async Task<Blog?> GetByIdAsync(int id)
        {
            return await _blogRepository.GetByIdAsync(id);
        }

        public async Task<IEnumerable<Blog>> GetActiveAsync()
        {
            return _blogRepository
                .GetQuery()
                .Where(x => x.IsActive)
                .AsEnumerable();
        }

        public async Task CreateAsync(Blog model)
        {
            await _blogRepository.AddAsync(model);
            await _blogRepository.SaveChangesAsync();
        }

        public async Task UpdateAsync(int id, Blog model)
        {
            var entity = await _blogRepository.GetByIdAsync(id);
            if (entity == null)
                throw new Exception("EyeCareTip not found");

            entity.Title = model.Title;
            entity.Description = model.Description;
            entity.IsActive = model.IsActive;

            _blogRepository.Update(entity);
            await _blogRepository.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _blogRepository.GetByIdAsync(id);
            if (entity == null)
                throw new Exception("Blog not found");

            _blogRepository.Remove(entity);
            await _blogRepository.SaveChangesAsync();
        }


        public async Task<PagedResult<Blog>> GetPagedAsync(int pageNumber, int pageSize)
        {
            return await _blogRepository.GetPagedAsync(pageNumber, pageSize);
        }

        public async Task<PagedResult<Blog>> GetActivePagedAsync(int pageNumber, int pageSize)
        {
            return await _blogRepository.GetActivePagedAsync(pageNumber, pageSize);
        }
    }
}
