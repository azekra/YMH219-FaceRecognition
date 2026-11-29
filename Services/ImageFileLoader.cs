using ImageMagick;
using OpenCvSharp;

namespace YMH219_FaceRecognition.Services;

public static class ImageFileLoader
{
    public static Mat LoadColor(string imagePath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(imagePath);

        if (!File.Exists(imagePath))
        {
            throw new FileNotFoundException("The selected image file was not found.", imagePath);
        }

        try
        {
            using var image = new MagickImage(imagePath);
            image.AutoOrient();
            image.Format = MagickFormat.Bmp;

            var encodedImage = image.ToByteArray();
            var decodedImage = Cv2.ImDecode(encodedImage, ImreadModes.Color);
            if (decodedImage.Empty())
            {
                decodedImage.Dispose();
                throw new InvalidDataException("The selected image could not be converted for face analysis.");
            }

            return decodedImage;
        }
        catch (MagickException exception)
        {
            throw new InvalidDataException(
                "The image format is unsupported or the file is damaged. Use a valid JPG, PNG, BMP, TIFF, or AVIF image.",
                exception);
        }
    }
}
