public class Project
{
    public string imageRoute;
    public string title;
    public string description;
    public List<string> tags;
    public string repoLink;
    public string projectLink;

    public Project(
        string imageRoute,
        string title,
        string description,
        List<string> tags,
        string repoLink,
        string projectLink
    )
    {
        if (string.IsNullOrEmpty(title) || string.IsNullOrEmpty(description))
        {
            throw new ArgumentException("title and description can't be null or Empty");
        }

        this.imageRoute = imageRoute;
        this.title = title;
        this.description = description;
        this.tags = tags;
        this.repoLink = repoLink;
        this.projectLink = projectLink;
    }
}
