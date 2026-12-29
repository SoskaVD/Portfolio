public class Profile
{
    public string about;
    public List<string> abilities;
    public List<string> languages;
    public string recidency;
    public DateOnly birthday;
    public string status;
    public string email;
    public string phone;

    public Profile(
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

        this.about = about;
        this.abilities = abilities;
        this.languages = languages;
        this.recidency = recidency;
        this.birthday = birthday;
        this.status = status;
        this.email = email;
        this.phone = phone;
    }
}

