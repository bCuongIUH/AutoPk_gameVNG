namespace AutoPKLogin.Models
{
    public class GameAccount
    {
        public bool IsChecked { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string Platform { get; set; }
        public string Server { get; set; }
        public string CharacterName { get; set; }
        public string LoginChannel { get; set; }
    }
}
