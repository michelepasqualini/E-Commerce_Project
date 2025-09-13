namespace UserService.Models
{ 
    public class UserModel
    {
        public int Id { get; set; }

        public string Email { get; set; }

        public string Status { get; set; }

        public DateTime Created_at { get; set; }

        public DateTime Updated_at { get; set; }
    }
}