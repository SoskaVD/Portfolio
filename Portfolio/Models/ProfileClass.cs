public class Profile
{
    public string Id { get; set; }
    public string About { get; set; }
    public List<string> Abilities { get; set; }
    public List<string> Languages { get; set; }
    public string Residency { get; set; }
    public string Status { get; set; }
    public string Email { get; set; }

    public Profile(
        string Id,
        string about,
        List<string> abilities,
        List<string> languages,
        string residency,
        string status,
        string email
    )
    {
        if (string.IsNullOrEmpty(about))
        {
            throw new ArgumentException("The about can't not be null or empty");
        }

        this.Id = Id;
        this.About = about;
        this.Abilities = abilities;
        this.Languages = languages;
        this.Residency = residency;
        this.Status = status;
        this.Email = email;
    }
}

