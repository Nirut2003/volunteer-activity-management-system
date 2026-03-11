namespace Project.Models
{
    public class ServiceResult
    {
        public bool Success { get; set; }
        public string? ErrorMessage { get; set; }
        public object? Data { get; set; }

        public static ServiceResult Ok(object? data = null)
        {
            return new ServiceResult
            {
                Success = true,
                Data = data
            };
        }

        public static ServiceResult Fail(string error)
        {
            return new ServiceResult
            {
                Success = false,
                ErrorMessage = error
            };
        }
    }
}
