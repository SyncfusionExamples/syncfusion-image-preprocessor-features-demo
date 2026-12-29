using SkiaSharp;
using Syncfusion.ImagePreProcessor;
using System.Drawing;
using System.Net.NetworkInformation;
using static System.Net.Mime.MediaTypeNames;

class Program
{
    public static void Main(string[] args)
    {
        // Input format  - png, jpeg, webp
        // Output format - png, jpeg, webp

        //Watermarking: Add watermarks to images for branding and copyright protection.
        //Resizing: Resize images to the desired dimensions.
        //Rotation and Flipping: Rotate and flip images to adjust their orientation.
        //Cropping: Crop images to extract specific regions.
        //Recoloring: Modify image colors to achieve the desired appearance.
        //Redaction: Permanently obscure sensitive information within images.

        CombinedPipeline();
        Resize();
        Rotate();
        Flip();
        RotateAndFlip();
        CropByRectangle();
        CropByPresetRatio();
        CropByCustomRatio();
        CropToShape();
        Recolor();
        AdjustImage();
        TextWatermark();
        ImageWatermark();
        BlurRedaction();
        PixelateRedaction();
        SolidRedaction();
        

        Console.WriteLine("All image processing operations completed successfully.");
    }

    // Combined pipeline
    public static void CombinedPipeline()
    {
        // Load the input file.
        using FileStream docStream = new FileStream("../../../Input/image1.jpeg", FileMode.Open, FileAccess.Read);
        // Create a new instance of the ImagePreprocessor.
        ImagePreprocessor processor = new ImagePreprocessor();
        // Configure crop, resize, recolor, redaction and watermark.
        ImageProcessingOptions options = new ImageProcessingOptions();
        options.Crop = new ImageCropOptions
        {
            Preset = ImageCropPreset.Ratio4x3
        };
        options.Resize = new ImageResizeOptions
        {
            Width = 800,
            Height = 500,
            MaintainAspectRatio = true
        };
        options.Color = new ImageColorOptions
        {
            RecolorEffect = ImageRecolorEffect.Grayscale
        };
        options.Redaction = new ImageRedactionOptions
        {
            Rectangles = new Rectangle[]
            {
                new Rectangle(20, 20, 100, 40)
            },
            Mode = ImageRedactionMode.Solid,
            Color = Color.Black
        };
        options.Watermark = new WatermarkOptions
        {
            TextWatermark = new TextWatermarkOptions
            {
                Text = "Draft",
                FontSize = 18,
                Color = Color.Gray
            },
            Position = WatermarkPosition.BottomCenter,
            Opacity = 0.6f
        };
        options.OutputFormat = ImageFormat.Jpeg;
        options.OutputQuality = 90;
        // Process the image.
        using Stream outputStream = processor.ProcessImage(docStream, options);
        // Save the processed image.
        using FileStream fileStream = new FileStream("../../../Output/CombinedPipeline.jpg", FileMode.Create, FileAccess.Write);
        outputStream.CopyTo(fileStream);
    }

    // Resize only
    public static void Resize()
    {
        // Load the input file.
        using FileStream docStream = new FileStream("../../../Input/image1.jpeg", FileMode.Open, FileAccess.Read);
        // Create a new instance of the ImagePreprocessor.
        ImagePreprocessor processor = new ImagePreprocessor();
        // Set the target size and maintain the aspect ratio.
        ImageProcessingOptions options = new ImageProcessingOptions();
        options.Resize = new ImageResizeOptions
        {
            Width = 800,
            Height = 600,
            MaintainAspectRatio = true
        };
        // Process the image.
        using Stream outputStream = processor.ProcessImage(docStream, options);
        // Save the processed image.
        using FileStream fileStream = new FileStream("../../../Output/Resize.png", FileMode.Create, FileAccess.Write);
        outputStream.CopyTo(fileStream);
    }

    // Rotate only
    public static void Rotate()
    {
        // Load the input file.
        using FileStream docStream = new FileStream("../../../Input/image1.jpeg", FileMode.Open, FileAccess.Read);
        // Create a new instance of the ImagePreprocessor.
        ImagePreprocessor processor = new ImagePreprocessor();
        // Rotate the image 90 degrees clockwise.
        ImageProcessingOptions options = new ImageProcessingOptions();
        options.Transform = new ImageTransformOptions
        {
            RotationAngle = 90
        };
        // Process the image.
        using Stream outputStream = processor.ProcessImage(docStream, options);
        // Save the processed image.
        using FileStream fileStream = new FileStream("../../../Output/Rotate.webp", FileMode.Create, FileAccess.Write);
        outputStream.CopyTo(fileStream);
    }

    // Flip only
    public static void Flip()
    {
        // Load the input file.
        using FileStream docStream = new FileStream("../../../Input/image3.webp", FileMode.Open, FileAccess.Read);
        // Create a new instance of the ImagePreprocessor.
        ImagePreprocessor processor = new ImagePreprocessor();
        // Flip the image horizontally.
        ImageProcessingOptions options = new ImageProcessingOptions();
        options.Transform = new ImageTransformOptions
        {
            FlipDirection = ImageFlipDirection.Horizontal
        };
        // Process the image.
        using Stream outputStream = processor.ProcessImage(docStream, options);
        // Save the processed image.
        using FileStream fileStream = new FileStream("../../../Output/Flip.png", FileMode.Create, FileAccess.Write);
        outputStream.CopyTo(fileStream);
    }

    // Rotate and flip
    public static void RotateAndFlip()
    {
        // Load the input file.
        using FileStream docStream = new FileStream("../../../Input/image1.jpeg", FileMode.Open, FileAccess.Read);
        // Create a new instance of the ImagePreprocessor.
        ImagePreprocessor processor = new ImagePreprocessor();
        // Rotate 45 degrees and flip vertically.
        ImageProcessingOptions options = new ImageProcessingOptions();
        options.Transform = new ImageTransformOptions
        {
            RotationAngle = 45,
            FlipDirection = ImageFlipDirection.Vertical
        };
        // Process the image.
        using Stream outputStream = processor.ProcessImage(docStream, options);
        // Save the processed image.
        using FileStream fileStream = new FileStream("../../../Output/RotateAndFlip.webp", FileMode.Create, FileAccess.Write);
        outputStream.CopyTo(fileStream);
    }

    // Crop by rectangle
    public static void CropByRectangle()
    {
        // Load the input file.
        using FileStream docStream = new FileStream("../../../Input/image1.jpeg", FileMode.Open, FileAccess.Read);
        // Create a new instance of the ImagePreprocessor.
        ImagePreprocessor processor = new ImagePreprocessor();
        // Crop the specified rectangular region.
        ImageProcessingOptions options = new ImageProcessingOptions();
        options.Crop = new ImageCropOptions
        {
            CropBounds = new Rectangle(50, 50, 400, 300)
        };
        // Process the image.
        using Stream outputStream = processor.ProcessImage(docStream, options);
        // Save the processed image.
        using FileStream fileStream = new FileStream("../../../Output/CropByRectangle.png", FileMode.Create, FileAccess.Write);
        outputStream.CopyTo(fileStream);
    }

    // Crop by preset ratio
    public static void CropByPresetRatio()
    {
        // Load the input file.
        using FileStream docStream = new FileStream("../../../Input/image3.webp", FileMode.Open, FileAccess.Read);
        // Create a new instance of the ImagePreprocessor.
        ImagePreprocessor processor = new ImagePreprocessor();
        // Crop the image to a 16:9 ratio.
        ImageProcessingOptions options = new ImageProcessingOptions();
        options.Crop = new ImageCropOptions
        {
            Preset = ImageCropPreset.Ratio16x9
        };
        // Process the image.
        using Stream outputStream = processor.ProcessImage(docStream, options);
        // Save the processed image.
        using FileStream fileStream = new FileStream("../../../Output/CropByPresetRatio.png", FileMode.Create, FileAccess.Write);
        outputStream.CopyTo(fileStream);
    }

    // Crop by custom ratio
    public static void CropByCustomRatio()
    {
        // Load the input file.
        using FileStream docStream = new FileStream("../../../Input/image4.webp", FileMode.Open, FileAccess.Read);
        // Create a new instance of the ImagePreprocessor.
        ImagePreprocessor processor = new ImagePreprocessor();
        // Crop the image to a 4:5 ratio.
        ImageProcessingOptions options = new ImageProcessingOptions();
        options.Crop = new ImageCropOptions
        {
            RatioWidth = 4,
            RatioHeight = 5
        };
        // Process the image.
        using Stream outputStream = processor.ProcessImage(docStream, options);
        // Save the processed image.
        using FileStream fileStream = new FileStream("../../../Output/CropByCustomRatio.png", FileMode.Create, FileAccess.Write);
        outputStream.CopyTo(fileStream);
    }

    // Crop to a shape
    public static void CropToShape()
    {
        // Load the input file.
        using FileStream docStream = new FileStream("../../../Input/image3.webp", FileMode.Open, FileAccess.Read);
        // Create a new instance of the ImagePreprocessor.
        ImagePreprocessor processor = new ImagePreprocessor();
        // Crop the image to a circular shape.
        ImageProcessingOptions options = new ImageProcessingOptions();
        options.Crop = new ImageCropOptions
        {
            Preset = ImageCropPreset.Circle
        };
        // Process the image.
        using Stream outputStream = processor.ProcessImage(docStream, options);
        // Save the processed image.
        using FileStream fileStream = new FileStream("../../../Output/CropToShape.jpeg", FileMode.Create, FileAccess.Write);
        outputStream.CopyTo(fileStream);
    }

    //  Recolor
    public static void Recolor()
    {
        // Load the input file.
        using FileStream docStream = new FileStream("../../../Input/image1.jpeg", FileMode.Open, FileAccess.Read);
        // Create a new instance of the ImagePreprocessor.
        ImagePreprocessor processor = new ImagePreprocessor();
        // Apply the sepia recolor effect.
        ImageProcessingOptions options = new ImageProcessingOptions();
        options.Color = new ImageColorOptions
        {
            RecolorEffect = ImageRecolorEffect.Sepia
        };
        // Process the image.
        using Stream outputStream = processor.ProcessImage(docStream, options);
        // Save the processed image.
        using FileStream fileStream = new FileStream("../../../Output/Recolor.png", FileMode.Create, FileAccess.Write);
        outputStream.CopyTo(fileStream);
    }

    // Adjust brightness, contrast and saturation
    public static void AdjustImage()
    {
        // Load the input file.
        using FileStream docStream = new FileStream("../../../Input/image3.webp", FileMode.Open, FileAccess.Read);
        // Create a new instance of the ImagePreprocessor.
        ImagePreprocessor processor = new ImagePreprocessor();
        // Adjust brightness, contrast and saturation.
        ImageProcessingOptions options = new ImageProcessingOptions();
        options.Color = new ImageColorOptions
        {
            Brightness = 0.1f,
            Contrast = 1.2f,
            Saturation = 0.8f,
            Sharpness = 1,
            DilateIterations = 1,
            ErodeIterations = 1,
        };
        // Process the image.
        using Stream outputStream = processor.ProcessImage(docStream, options);
        // Save the processed image.
        using FileStream fileStream = new FileStream("../../../Output/AdjustImage.jpeg", FileMode.Create, FileAccess.Write);
        outputStream.CopyTo(fileStream);
    }

    // Text watermark
    public static void TextWatermark()
    {
        // Load the input file.
        using FileStream docStream = new FileStream("../../../Input/image1.jpeg", FileMode.Open, FileAccess.Read);
        // Create a new instance of the ImagePreprocessor.
        ImagePreprocessor processor = new ImagePreprocessor();

        // Add a confidential text watermark.
        ImageProcessingOptions options = new ImageProcessingOptions();
        options.Watermark = new WatermarkOptions
        {
            TextWatermark = new TextWatermarkOptions
            {
                Text = "Confidential",
                FontSize = 24,
                Color = Color.Red
            },
            Position = WatermarkPosition.Center,
            Opacity = 0.5f,
            RotationAngle = 30,
            Margin = 10
        };
        // Process the image.
        using Stream outputStream = processor.ProcessImage(docStream, options);
        // Save the processed image.
        using FileStream fileStream = new FileStream("../../../Output/TextWatermark.png", FileMode.Create, FileAccess.Write);
        outputStream.CopyTo(fileStream);
    }

    // Image watermark
    public static void ImageWatermark()
    {
        // Load the input file.
        using FileStream docStream = new FileStream("../../../Input/image4.webp", FileMode.Open, FileAccess.Read);
        // Create a new instance of the ImagePreprocessor.
        ImagePreprocessor processor = new ImagePreprocessor();
        // Load the watermark image.
        using FileStream logoStream = new FileStream("../../../Input/logo.png", FileMode.Open, FileAccess.Read);
        // Add the image watermark.
        ImageProcessingOptions options = new ImageProcessingOptions();
        options.Watermark = new WatermarkOptions
        {
            ImageStream = logoStream,
            Position = WatermarkPosition.TopLeft,
            Opacity = 0.7f
        };
        // Process the image.
        using Stream outputStream = processor.ProcessImage(docStream, options);
        // Save the processed image.
        using FileStream fileStream = new FileStream("../../../Output/ImageWatermark.png", FileMode.Create, FileAccess.Write);
        outputStream.CopyTo(fileStream);
    }

    // Blur redaction
    public static void BlurRedaction()
    {
        // Load the input file.
        using FileStream docStream = new FileStream("../../../Input/image1.jpeg", FileMode.Open, FileAccess.Read);
        // Create a new instance of the ImagePreprocessor.
        ImagePreprocessor processor = new ImagePreprocessor();
        // Apply blur redaction to the specified rectangle.
        ImageProcessingOptions options = new ImageProcessingOptions();
        options.Redaction = new ImageRedactionOptions
        {
            Rectangles = new Rectangle[]
            {
                new Rectangle(100, 100, 200, 100)
            },
            Mode = ImageRedactionMode.Blur
        };
        // Process the image.
        using Stream outputStream = processor.ProcessImage(docStream, options);
        // Save the processed image.
        using FileStream fileStream = new FileStream("../../../Output/BlurRedaction.png", FileMode.Create, FileAccess.Write);
        outputStream.CopyTo(fileStream);
    }

    // Pixelate redaction
    public static void PixelateRedaction()
    {
        // Load the input file.
        using FileStream docStream = new FileStream("../../../Input/image1.jpeg", FileMode.Open, FileAccess.Read);
        // Create a new instance of the ImagePreprocessor.
        ImagePreprocessor processor = new ImagePreprocessor();
        // Apply pixelate redaction to the specified rectangle.
        ImageProcessingOptions options = new ImageProcessingOptions();
        options.Redaction = new ImageRedactionOptions
        {
            Rectangles = new Rectangle[]
            {
                new Rectangle(100, 100, 200, 100)
            },
            Mode = ImageRedactionMode.Pixelate
        };
        // Process the image.
        using Stream outputStream = processor.ProcessImage(docStream, options);
        // Save the processed image.
        using FileStream fileStream = new FileStream("../../../Output/PixelateRedaction.png", FileMode.Create, FileAccess.Write);
        outputStream.CopyTo(fileStream);
    }

    // Solid redaction
    public static void SolidRedaction()
    {
        // Load the input file.
        using FileStream docStream = new FileStream("../../../Input/image1.jpeg", FileMode.Open, FileAccess.Read);
        // Create a new instance of the ImagePreprocessor.
        ImagePreprocessor processor = new ImagePreprocessor();
        // Apply solid black redaction to the specified rectangle.
        ImageProcessingOptions options = new ImageProcessingOptions();
        options.Redaction = new ImageRedactionOptions
        {
            Rectangles = new Rectangle[]
            {
                new Rectangle(100, 100, 200, 100)
            },
            Mode = ImageRedactionMode.Solid,
            Color = Color.Black
        };
        // Process the image.
        using Stream outputStream = processor.ProcessImage(docStream, options);
        // Save the processed image.
        using FileStream fileStream = new FileStream("../../../Output/SolidRedaction.png", FileMode.Create, FileAccess.Write);
        outputStream.CopyTo(fileStream);
    }

    
    
}