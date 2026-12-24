

namespace AfaEnergyDashboard.Application.Utilities
{
    public class Result<T>
    {
        public string Code { get; set; }
        public string Message { get; set; }
        public string Status { get; set; }
        public T Body { set; get; }
    }

    public static class IdExtension
    {
        public static string GenerateId(int numOfCharacter)
        {
            return Guid.NewGuid().ToString("N").Substring(0, numOfCharacter);
        }
    }
}
