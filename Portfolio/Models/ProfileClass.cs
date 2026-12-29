public class Profile
{
    public string ID { get; set; }
    public string About { get; set; }
    public List<string> Abilities { get; set; }
    public List<string> Languages { get; set; }
    public string Recidency { get; set; }
    public DateOnly Birthday { get; set; }
    public string Status { get; set; }
    public string Email { get; set; }
    public string Phone { get; set; }

    public Profile(
        string ID,
        string about,
        List<string> abilities,
        List<string> languages,
        string recidency,
        DateOnly birthday,
        string status,
        string email,
        string phone
    )
    {
        if (string.IsNullOrEmpty(about))
        {
            throw new ArgumentException("The about can't not be null or empty");
        }

        this.ID = ID;
        this.About = about;
        this.Abilities = abilities;
        this.Languages = languages;
        this.Recidency = recidency;
        this.Birthday = birthday;
        this.Status = status;
        this.Email = email;
        this.Phone = phone;
    }
}

