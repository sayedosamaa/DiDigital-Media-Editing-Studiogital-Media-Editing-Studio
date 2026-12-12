using MediaStudio.Core.Accounts;
using MediaStudio.Core.Projects;

namespace MediaStudio.Module1.Projects;

/// <summary>
/// Director: knows the recipe for each project template and drives the builder.
/// </summary>
public class ProjectTemplateDirector
{
    public Project Construct(ProjectBuilder builder, ProjectTemplate template,
                             string name, User owner, ProjectVisibility visibility)
    {
        builder.Reset()
               .WithName(name)
               .OwnedBy(owner)
               .WithVisibility(visibility);

        switch (template)
        {
            case ProjectTemplate.SocialVideo:
                builder.WithSettings(ProjectSettings.Vertical1080)
                       .WithDescription("Short vertical video for social media (9:16).");
                break;

            case ProjectTemplate.WebVideo:
                builder.WithSettings(ProjectSettings.Landscape1080)
                       .WithDescription("Landscape video for websites and video platforms (16:9).");
                break;

            case ProjectTemplate.Podcast:
                builder.WithSettings(ProjectSettings.AudioOnly)
                       .WithDescription("Audio-only podcast episode.");
                break;

            case ProjectTemplate.Blank:
                break;
        }

        return builder.Build();
    }
}
