using MediaStudio.Module2.Importers;

namespace MediaStudio.Module2.Validation;

public class ImageValidator : AssetValidator
{
    protected override string MediaName => "image";
    protected override IReadOnlyCollection<string> AllowedExtensions => MediaExtensions.Image;
}

public class AudioValidator : AssetValidator
{
    protected override string MediaName => "audio";
    protected override IReadOnlyCollection<string> AllowedExtensions => MediaExtensions.Audio;
}

public class VideoValidator : AssetValidator
{
    protected override string MediaName => "video";
    protected override IReadOnlyCollection<string> AllowedExtensions => MediaExtensions.Video;
}

public class TextValidator : AssetValidator
{
    protected override string MediaName => "text";
    protected override IReadOnlyCollection<string> AllowedExtensions => MediaExtensions.Text;
}