using System.ComponentModel.DataAnnotations;
using DoctorPortal.Application.DTOs;
using DoctorPortal.Application.Services;
using DocPortal.Domain.Entities.Doctors;
using DoctorPortal.Infrastructure.Repositories;

namespace DoctorProtal.Tests
{
    public class RichContentTests
    {
        [Fact]
        public async Task EyeCareTip_body_text_round_trips_through_create_update_and_reads()
        {
            using var db = new TestDatabase();
            var service = new EyeCareTipService(new EyeCareTipRepository(db.Context));

            var created = await service.CreateAsync(new CreateEyeCareTipDto
            {
                Title = "معاینه چشم",
                Description = "خلاصه",
                BodyText = "<h2>هر چند وقت یک‌بار؟</h2><p>هر ۱ تا ۲ سال.</p>",
                IsActive = true
            });

            Assert.Equal("<h2>هر چند وقت یک‌بار؟</h2><p>هر ۱ تا ۲ سال.</p>", created.BodyText);

            var adminPage = await service.GetPagedAsync(new EyeCareTipQueryDto());
            Assert.Equal(created.BodyText, adminPage.Items.Single().BodyText);

            var publicItem = await service.GetPublicByIdAsync(created.Id);
            Assert.NotNull(publicItem);
            Assert.Equal(created.BodyText, publicItem!.BodyText);

            await service.UpdateAsync(created.Id, new UpdateEyeCareTipDto
            {
                Title = "معاینه چشم",
                Description = "خلاصه تازه",
                BodyText = "<p>ویرایش شد</p>",
                IsActive = true
            });

            var updated = await service.GetByIdAsync(created.Id);
            Assert.NotNull(updated);
            Assert.Equal("<p>ویرایش شد</p>", updated!.BodyText);
        }

        [Fact]
        public async Task EyeCareTip_without_a_body_still_saves()
        {
            using var db = new TestDatabase();
            var service = new EyeCareTipService(new EyeCareTipRepository(db.Context));

            var created = await service.CreateAsync(new CreateEyeCareTipDto
            {
                Title = "بدون متن",
                Description = "خلاصه",
                IsActive = true
            });

            Assert.Null(created.BodyText);
            Assert.NotNull(await service.GetPublicByIdAsync(created.Id));
        }

        [Fact]
        public async Task DoctorProfile_update_accepts_the_current_public_title_and_bio_length()
        {
            using var db = new TestDatabase();
            var profile = new DoctorProfile
            {
                FullName = "نام قبلی",
                ClinicInfo = "بیوگرافی قبلی",
                ImageUrl = "photo.jpg"
            };
            db.Context.DoctorProfiles.Add(profile);
            await db.Context.SaveChangesAsync();

            // Mirrors the deployed record: a 51-character title and a 1080-character bio.
            var dto = new UpdateDoctorProfileDto
            {
                FullName = "درباره دکتر رکسانا حق‌پرست | متخصص و جراح چشم‌پزشکی",
                ClinicInfo = new string('ب', 1080),
                Specialty = "فلوشیپ بیماری شبکیه",
                Education = "مدرک تخصصی چشم‌پزشکی",
                Services = "عمل بلفاروپلاستی بدون بیهوشی"
            };

            var validation = new List<ValidationResult>();
            Assert.True(Validator.TryValidateObject(dto, new ValidationContext(dto), validation, true));

            var service = new DoctorPortalService(new DoctorPortalRepository(db.Context));
            var updated = await service.UpdateAsync(dto);

            Assert.Equal(dto.FullName, updated.FullName);
            Assert.Equal(1080, updated.ClinicInfo.Length);
            Assert.Equal(dto.Specialty, updated.Specialty);
            Assert.Equal(dto.Education, updated.Education);
            Assert.Equal(dto.Services, updated.Services);

            var reloaded = await service.GetProfileAsync();
            Assert.NotNull(reloaded);
            Assert.Equal(dto.FullName, reloaded!.FullName);
            Assert.Equal(dto.Specialty, reloaded.Specialty);
            Assert.Equal(dto.Education, reloaded.Education);
            Assert.Equal(dto.Services, reloaded.Services);
        }
    }
}
