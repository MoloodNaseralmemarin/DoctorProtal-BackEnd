using DoctorPortal.Application.DTOs;
using DoctorPortal.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;


namespace DoctorPortal.Application.Services
{
    public class FooterService : IFooterService
    {
        private readonly IFooterRepository _footerRepository;
        public FooterService(IFooterRepository footerRepository)
        {
            _footerRepository = footerRepository;
        }
        public async Task<FooterDto> GetFooterAsync()
        {
            var footer = await _footerRepository
                .GetQuery()
                .Include(x => x.AddressLines)
                .Include(x => x.Services)
                .Include(x => x.Socials)
                .FirstOrDefaultAsync();

            if (footer == null)
                return null;

            return new FooterDto
            {
                Address = new AddressDto
                {
                    Title = footer.AddressTitle,
                    Lines = footer.AddressLines
                        .Select(x => x.Text)
                        .ToList(),
                    Phone = new PhoneDto
                    {
                        Landline = footer.Landline,
                        Mobile = footer.Mobile
                    }
                },

                Services = footer.Services
                    .Select(x => x.Title)
                    .ToList(),

                Social = footer.Socials
                    .Select(x => new SocialDto
                    {
                        Icon = x.Icon,
                        Link = x.Link
                    })
                    .ToList(),

                Copyright = footer.Copyright
            };
        }
    }
}
