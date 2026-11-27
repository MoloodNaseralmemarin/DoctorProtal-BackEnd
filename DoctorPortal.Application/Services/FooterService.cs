using DoctorPortal.Application.DTOs;
using DoctorPortal.Domain.Common;
using DoctorPortal.Domain.Entities.Footers;
using DoctorPortal.Domain.Interfaces;
using FooterServiceEntity = DoctorPortal.Domain.Entities.Footers.FooterService;

namespace DoctorPortal.Application.Services
{
    public class FooterService : IFooterService
    {
        private const string LogoFolder = "footer";

        private readonly IFooterRepository _footers;
        private readonly IGenericRepository<FooterAddressLine> _addressLines;
        private readonly IGenericRepository<FooterServiceEntity> _footerServices;
        private readonly IGenericRepository<FooterSocial> _socials;
        private readonly IGenericRepository<FooterLink> _links;
        private readonly IMediaUrlResolver _media;

        public FooterService(
            IFooterRepository footers,
            IGenericRepository<FooterAddressLine> addressLines,
            IGenericRepository<FooterServiceEntity> footerServices,
            IGenericRepository<FooterSocial> socials,
            IGenericRepository<FooterLink> links,
            IMediaUrlResolver media)
        {
            _footers = footers;
            _addressLines = addressLines;
            _footerServices = footerServices;
            _socials = socials;
            _links = links;
            _media = media;
        }

        // ---------- Public ----------

        public async Task<FooterDto?> GetFooterAsync()
        {
            var footer = await _footers.GetAggregateAsync();

            if (footer is null || !footer.IsPublished)
                return null;

            return new FooterDto
            {
                Address = new AddressDto
                {
                    Title = footer.AddressTitle,
                    Lines = footer.AddressLines
                        .Where(l => !l.IsDeleted)
                        .OrderBy(l => l.Id)
                        .Select(l => l.Text)
                        .ToList(),
                    Phone = new PhoneDto
                    {
                        Landline = footer.Landline,
                        Mobile = footer.Mobile
                    }
                },
                Services = footer.Services
                    .Where(s => !s.IsDeleted)
                    .OrderBy(s => s.Id)
                    .Select(s => s.Title)
                    .ToList(),
                Social = footer.Socials
                    .Where(s => !s.IsDeleted)
                    .OrderBy(s => s.Id)
                    .Select(s => new SocialDto { Icon = s.Icon, Link = s.Link })
                    .ToList(),
                Copyright = footer.Copyright,
                LogoUrl = _media.Resolve(footer.LogoUrl, LogoFolder),
                Email = footer.Email,
                Description = footer.Description,
                NavigationLinks = PublicLinks(footer, FooterLinkGroup.Navigation),
                UsefulLinks = PublicLinks(footer, FooterLinkGroup.Useful)
            };
        }

        private static List<FooterLinkDto> PublicLinks(Footer footer, FooterLinkGroup group)
            => footer.Links
                .Where(l => !l.IsDeleted && l.IsActive && l.Group == group)
                .OrderBy(l => l.SortOrder)
                .ThenBy(l => l.Id)
                .Select(l => new FooterLinkDto
                {
                    Id = l.Id,
                    Title = l.Title,
                    Url = l.Url,
                    Group = l.Group,
                    SortOrder = l.SortOrder
                })
                .ToList();

        // ---------- Admin ----------

        public async Task<FooterAdminDto?> GetAdminAsync()
        {
            var footer = await _footers.GetAggregateAsync(includeDeleted: true);
            return footer is null ? null : MapAdmin(footer);
        }

        public async Task<FooterAdminDto> CreateAsync(UpdateFooterDto dto)
        {
            if (await _footers.AnyFooterAsync())
                throw new ConflictException(
                    "A footer already exists. Only one footer is allowed; update it instead.");

            var footer = new Footer();
            Apply(footer, dto);

            await _footers.AddAsync(footer);
            await _footers.SaveChangesAsync();

            return MapAdmin(footer);
        }

        public async Task<FooterAdminDto> UpdateAsync(UpdateFooterDto dto)
        {
            var footer = await RequireFooterAsync(includeDeleted: true);
            Apply(footer, dto);

            _footers.Update(footer);
            await _footers.SaveChangesAsync();

            return MapAdmin(footer);
        }

        public async Task<FooterAdminDto> SetLogoAsync(string? logoUrl)
        {
            var footer = await RequireFooterAsync(includeDeleted: true);
            footer.LogoUrl = string.IsNullOrWhiteSpace(logoUrl) ? null : logoUrl;

            _footers.Update(footer);
            await _footers.SaveChangesAsync();

            return MapAdmin(footer);
        }

        public async Task DeleteAsync()
        {
            var footer = await RequireFooterAsync(includeDeleted: false);

            foreach (var line in footer.AddressLines)
                _addressLines.Remove(line);

            foreach (var service in footer.Services)
                _footerServices.Remove(service);

            foreach (var social in footer.Socials)
                _socials.Remove(social);

            foreach (var link in footer.Links)
                _links.Remove(link);

            _footers.Remove(footer);
            await _footers.SaveChangesAsync();
        }

        public async Task<FooterAdminDto> RestoreAsync()
        {
            var footer = await RequireFooterAsync(includeDeleted: true);

            if (!footer.IsDeleted)
                throw new ConflictException("Footer is not deleted.");

            _footers.Restore(footer);

            foreach (var line in footer.AddressLines.Where(x => x.IsDeleted))
                _addressLines.Restore(line);

            foreach (var service in footer.Services.Where(x => x.IsDeleted))
                _footerServices.Restore(service);

            foreach (var social in footer.Socials.Where(x => x.IsDeleted))
                _socials.Restore(social);

            foreach (var link in footer.Links.Where(x => x.IsDeleted))
                _links.Restore(link);

            await _footers.SaveChangesAsync();

            return MapAdmin(footer);
        }

        // ---------- Address lines ----------

        public async Task<FooterAdminDto> AddAddressLineAsync(UpsertFooterAddressLineDto dto)
        {
            var footer = await RequireFooterAsync(includeDeleted: true);

            footer.AddressLines.Add(new FooterAddressLine
            {
                FooterId = footer.Id,
                Text = dto.Text.Trim()
            });

            await _footers.SaveChangesAsync();

            return MapAdmin(footer);
        }

        public async Task<FooterAdminDto> UpdateAddressLineAsync(int id, UpsertFooterAddressLineDto dto)
        {
            var footer = await RequireFooterAsync(includeDeleted: true);
            var line = FindChild(footer.AddressLines, id, "Footer address line not found.");

            line.Text = dto.Text.Trim();
            _addressLines.Update(line);
            await _footers.SaveChangesAsync();

            return MapAdmin(footer);
        }

        public async Task<FooterAdminDto> DeleteAddressLineAsync(int id)
        {
            var footer = await RequireFooterAsync(includeDeleted: true);
            var line = FindChild(footer.AddressLines, id, "Footer address line not found.");

            _addressLines.Remove(line);
            await _footers.SaveChangesAsync();
            line.IsDeleted = true;

            return MapAdmin(footer);
        }

        public async Task<FooterAdminDto> RestoreAddressLineAsync(int id)
        {
            var footer = await RequireFooterAsync(includeDeleted: true);
            var line = FindChild(footer.AddressLines, id, "Footer address line not found.");

            _addressLines.Restore(line);
            await _footers.SaveChangesAsync();

            return MapAdmin(footer);
        }

        // ---------- Footer services ----------

        public async Task<FooterAdminDto> AddServiceAsync(UpsertFooterServiceDto dto)
        {
            var footer = await RequireFooterAsync(includeDeleted: true);

            footer.Services.Add(new FooterServiceEntity
            {
                FooterId = footer.Id,
                Title = dto.Title.Trim()
            });

            await _footers.SaveChangesAsync();

            return MapAdmin(footer);
        }

        public async Task<FooterAdminDto> UpdateServiceAsync(int id, UpsertFooterServiceDto dto)
        {
            var footer = await RequireFooterAsync(includeDeleted: true);
            var service = FindChild(footer.Services, id, "Footer service not found.");

            service.Title = dto.Title.Trim();
            _footerServices.Update(service);
            await _footers.SaveChangesAsync();

            return MapAdmin(footer);
        }

        public async Task<FooterAdminDto> DeleteServiceAsync(int id)
        {
            var footer = await RequireFooterAsync(includeDeleted: true);
            var service = FindChild(footer.Services, id, "Footer service not found.");

            _footerServices.Remove(service);
            await _footers.SaveChangesAsync();
            service.IsDeleted = true;

            return MapAdmin(footer);
        }

        public async Task<FooterAdminDto> RestoreServiceAsync(int id)
        {
            var footer = await RequireFooterAsync(includeDeleted: true);
            var service = FindChild(footer.Services, id, "Footer service not found.");

            _footerServices.Restore(service);
            await _footers.SaveChangesAsync();

            return MapAdmin(footer);
        }

        // ---------- Socials ----------

        public async Task<FooterAdminDto> AddSocialAsync(UpsertFooterSocialDto dto)
        {
            var footer = await RequireFooterAsync(includeDeleted: true);

            footer.Socials.Add(new FooterSocial
            {
                FooterId = footer.Id,
                Icon = dto.Icon.Trim(),
                Link = dto.Link.Trim()
            });

            await _footers.SaveChangesAsync();

            return MapAdmin(footer);
        }

        public async Task<FooterAdminDto> UpdateSocialAsync(int id, UpsertFooterSocialDto dto)
        {
            var footer = await RequireFooterAsync(includeDeleted: true);
            var social = FindChild(footer.Socials, id, "Footer social link not found.");

            social.Icon = dto.Icon.Trim();
            social.Link = dto.Link.Trim();

            _socials.Update(social);
            await _footers.SaveChangesAsync();

            return MapAdmin(footer);
        }

        public async Task<FooterAdminDto> DeleteSocialAsync(int id)
        {
            var footer = await RequireFooterAsync(includeDeleted: true);
            var social = FindChild(footer.Socials, id, "Footer social link not found.");

            _socials.Remove(social);
            await _footers.SaveChangesAsync();
            social.IsDeleted = true;

            return MapAdmin(footer);
        }

        public async Task<FooterAdminDto> RestoreSocialAsync(int id)
        {
            var footer = await RequireFooterAsync(includeDeleted: true);
            var social = FindChild(footer.Socials, id, "Footer social link not found.");

            _socials.Restore(social);
            await _footers.SaveChangesAsync();

            return MapAdmin(footer);
        }

        // ---------- Links ----------

        public async Task<FooterAdminDto> AddLinkAsync(UpsertFooterLinkDto dto)
        {
            var footer = await RequireFooterAsync(includeDeleted: true);

            footer.Links.Add(new FooterLink
            {
                FooterId = footer.Id,
                Title = dto.Title.Trim(),
                Url = NormalizeUrl(dto.Url),
                Group = dto.Group,
                SortOrder = dto.SortOrder,
                IsActive = dto.IsActive
            });

            await _footers.SaveChangesAsync();

            return MapAdmin(footer);
        }

        public async Task<FooterAdminDto> UpdateLinkAsync(int id, UpsertFooterLinkDto dto)
        {
            var footer = await RequireFooterAsync(includeDeleted: true);
            var link = FindChild(footer.Links, id, "Footer link not found.");

            link.Title = dto.Title.Trim();
            link.Url = NormalizeUrl(dto.Url);
            link.Group = dto.Group;
            link.SortOrder = dto.SortOrder;
            link.IsActive = dto.IsActive;

            _links.Update(link);
            await _footers.SaveChangesAsync();

            return MapAdmin(footer);
        }

        public async Task<FooterAdminDto> DeleteLinkAsync(int id)
        {
            var footer = await RequireFooterAsync(includeDeleted: true);
            var link = FindChild(footer.Links, id, "Footer link not found.");

            _links.Remove(link);
            await _footers.SaveChangesAsync();
            link.IsDeleted = true;

            return MapAdmin(footer);
        }

        public async Task<FooterAdminDto> RestoreLinkAsync(int id)
        {
            var footer = await RequireFooterAsync(includeDeleted: true);
            var link = FindChild(footer.Links, id, "Footer link not found.");

            _links.Restore(link);
            await _footers.SaveChangesAsync();

            return MapAdmin(footer);
        }

        // ---------- helpers ----------

        private async Task<Footer> RequireFooterAsync(bool includeDeleted)
            => await _footers.GetAggregateAsync(includeDeleted)
               ?? throw new NotFoundException("Footer has not been created yet.");

        private static TChild FindChild<TChild>(IEnumerable<TChild> children, int id, string notFoundMessage)
            where TChild : DocPortal.Domain.Entities.Common.BaseEntity
            => children.FirstOrDefault(c => c.Id == id)
               ?? throw new NotFoundException(notFoundMessage);

        /// <summary>Accepts absolute URLs and site-relative paths only.</summary>
        private static string NormalizeUrl(string url)
        {
            var value = url.Trim();

            if (value.StartsWith('/'))
                return value;

            if (Uri.TryCreate(value, UriKind.Absolute, out var uri) &&
                (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps))
                return value;

            throw new ValidationAppException("Url must be an absolute http(s) URL or a path starting with '/'.");
        }

        private static void Apply(Footer footer, UpdateFooterDto dto)
        {
            footer.AddressTitle = Clean(dto.AddressTitle);
            footer.Landline = Clean(dto.Landline);
            footer.Mobile = Clean(dto.Mobile);
            footer.Copyright = Clean(dto.Copyright);
            footer.Email = Clean(dto.Email);
            footer.Description = Clean(dto.Description);
            footer.IsPublished = dto.IsPublished;
        }

        private static string? Clean(string? value)
            => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

        private FooterAdminDto MapAdmin(Footer footer) => new()
        {
            Id = footer.Id,
            AddressTitle = footer.AddressTitle,
            Landline = footer.Landline,
            Mobile = footer.Mobile,
            Copyright = footer.Copyright,
            LogoUrl = footer.LogoUrl,
            Email = footer.Email,
            Description = footer.Description,
            IsPublished = footer.IsPublished,
            CreatedAt = footer.CreatedAt,
            UpdatedAt = footer.UpdatedAt,
            AddressLines = footer.AddressLines
                .OrderBy(x => x.Id)
                .Select(x => new FooterAddressLineDto { Id = x.Id, Text = x.Text, IsDeleted = x.IsDeleted })
                .ToList(),
            Services = footer.Services
                .OrderBy(x => x.Id)
                .Select(x => new FooterServiceItemDto { Id = x.Id, Title = x.Title, IsDeleted = x.IsDeleted })
                .ToList(),
            Socials = footer.Socials
                .OrderBy(x => x.Id)
                .Select(x => new FooterSocialItemDto { Id = x.Id, Icon = x.Icon, Link = x.Link, IsDeleted = x.IsDeleted })
                .ToList(),
            Links = footer.Links
                .OrderBy(x => x.Group)
                .ThenBy(x => x.SortOrder)
                .ThenBy(x => x.Id)
                .Select(x => new FooterLinkItemDto
                {
                    Id = x.Id,
                    Title = x.Title,
                    Url = x.Url,
                    Group = x.Group,
                    SortOrder = x.SortOrder,
                    IsActive = x.IsActive,
                    IsDeleted = x.IsDeleted
                })
                .ToList()
        };
    }
}
