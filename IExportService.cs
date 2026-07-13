namespace CipherVault
{
    public interface IExportService
    {
        Task<byte[]> ExportPasswordAsync(int UserId);
    }
}
