namespace SorteoApp.Models.Dtos
{
    public class AdminLoginDto
    {
        public string Username { get; set; } = default!;
        public string Password { get; set; } = default!;
    }

    public class AdminRegisterDto
    {
        public string Username { get; set; } = default!;
        public string Password { get; set; } = default!;
    }
}
