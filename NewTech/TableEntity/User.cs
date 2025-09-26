namespace NewTech.TableEntity
{
    public class User : TableEntity
    {
        public int Id {  get; set; }
        public int RoleId { get; set; }
        public string Fio { get; set; }
        public string Login { get; set; }
        public string Password { get; set; }

        public bool Guest { get; set; }
    }
}
