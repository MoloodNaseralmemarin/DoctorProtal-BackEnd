namespace DoctorPortal.Application.Services
{
    /// <summary>
    /// Converts a stored media value into an absolute URL.
    /// Stored values may be:
    ///  - an absolute URL (returned unchanged),
    ///  - a root-relative path such as "/images/footer/logo.png",
    ///  - a bare file name such as "01.jpg" (legacy gallery/banner rows).
    /// </summary>
    public interface IMediaUrlResolver
    {
        string? Resolve(string? storedValue, string defaultFolder);
    }
}
