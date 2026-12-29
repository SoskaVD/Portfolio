public class Project
{
    public string ID { get; set; }
    public string Slug { get; set; }
    public string ImageRoute { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public List<string> Tags { get; set; }
    public string? RepoLink { get; set; }
    public string? ProjectLink { get; set; }

    public Project(
        string ID,
        string slug,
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

        this.ImageRoute = imageRoute;
        this.Title = title;
        this.Description = description;
        this.Tags = tags;
        this.RepoLink = repoLink;
        this.ProjectLink = projectLink;
        this.ID = ID;
        this.Slug = slug;
    }
}
