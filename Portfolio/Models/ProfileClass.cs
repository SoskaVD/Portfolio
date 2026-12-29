public class Profile
{
    public string about;

    public Profile (string about)
    {
        if (string.IsNullOrEmpty(about))
        {
            throw new ArgumentException ("The about can't not be null or empty");
        }

        this.about = about;
    }
}