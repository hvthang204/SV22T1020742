using System.Text.Json;

namespace SV22T1020742.Shop.AppCodes
{
    /// <summary>
    /// Tiện ích truy cập ngữ cảnh ứng dụng web
    /// </summary>
    public static class ApplicationContext
    {
        private static IHttpContextAccessor? _httpContextAccessor;
        private static IWebHostEnvironment? _webHostEnvironment;
        private static IConfiguration? _configuration;

        public static void Configure(
            IHttpContextAccessor httpContextAccessor,
            IWebHostEnvironment webHostEnvironment,
            IConfiguration configuration)
        {
            _httpContextAccessor = httpContextAccessor ?? throw new ArgumentNullException(nameof(httpContextAccessor));
            _webHostEnvironment = webHostEnvironment ?? throw new ArgumentNullException(nameof(webHostEnvironment));
            _configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
        }

        public static HttpContext? HttpContext => _httpContextAccessor?.HttpContext;
        public static IWebHostEnvironment? WebHostEnvironment => _webHostEnvironment;
        public static IConfiguration? Configuration => _configuration;

        public static string BaseURL => $"{HttpContext?.Request.Scheme}://{HttpContext?.Request.Host}/";
        public static string WWWRootPath => _webHostEnvironment?.WebRootPath ?? string.Empty;
        public static string ApplicationRootPath => _webHostEnvironment?.ContentRootPath ?? string.Empty;

        public static void SetSessionData(string key, object value)
        {
            try
            {
                string sValue = JsonSerializer.Serialize(value);
                if (!string.IsNullOrWhiteSpace(sValue))
                    _httpContextAccessor?.HttpContext?.Session.SetString(key, sValue);
            }
            catch
            {
            }
        }

        public static T? GetSessionData<T>(string key) where T : class
        {
            try
            {
                string sValue = _httpContextAccessor?.HttpContext?.Session.GetString(key) ?? "";
                if (!string.IsNullOrWhiteSpace(sValue))
                    return JsonSerializer.Deserialize<T>(sValue);
            }
            catch
            {
            }

            return null;
        }

        public static string GetConfigValue(string name) => _configuration?[name] ?? "";

        public static int PageSize
        {
            get
            {
                var s = GetConfigValue("PageSize");
                return int.TryParse(s, out int pageSize) ? pageSize : 20;
            }
        }
    }
}
