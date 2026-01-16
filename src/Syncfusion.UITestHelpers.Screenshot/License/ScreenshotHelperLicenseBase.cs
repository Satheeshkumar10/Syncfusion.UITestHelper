
using Syncfusion.UITestHelpers.Core;
using VisualTestUtils;
using VisualTestUtils.MagickNet;


namespace Syncfusion.UITestHelpers.Screenshot
{
    public abstract class  ScreenshotHelperLicenseBase
    {
        private readonly string relativeOutDirectory = Path.Combine("..", "..", "..", "Images", "snapshots");
        // Your common fields
        protected readonly VisualRegressionTester _visualRegressionTester;
        protected readonly IImageEditorFactory _imageEditorFactory;
        protected readonly VisualTestContext _visualTestContext;
        protected readonly IApp _app;
        protected readonly IAndroidApp _android;
        protected readonly IWindowsApp _Windows;
        protected readonly IIOSApp _iOS;
        protected readonly TestDevice _testDevice;

        public ScreenshotHelperLicenseBase(IApp app, TestDevice testDevice) 
        {
            _app = app;
            _testDevice = testDevice;
            _visualTestContext = new VisualTestContext();
            _imageEditorFactory = new MagickNetImageEditorFactory();

            string ciArtifactsDirectory = Environment.GetEnvironmentVariable("BUILD_ARTIFACTSTAGINGDIRECTORY");
            if (ciArtifactsDirectory != null)
                ciArtifactsDirectory = Path.Combine(ciArtifactsDirectory, "Controls.TestCases.Shared.Tests");

            string projectRoot = Path.GetDirectoryName(AppDomain.CurrentDomain.BaseDirectory)!;
            _visualRegressionTester = new VisualRegressionTester(
                Path.Combine(projectRoot, "Images"),
                new MagickNetVisualComparer(),
                new MagickNetVisualDiffGenerator(),
                ciArtifactsDirectory);
        }

        public void TakeAndCompareScreenshotsLicense(string name)
        {
            byte[] screenshotBytes = TakeScreenshotInternal();
            var image = new ImageSnapshot(screenshotBytes, ImageSnapshotFormat.PNG);

            // Cropping logic based on platform
            IImageEditor editor = _imageEditorFactory.CreateImageEditor(image);
            (int width, int height) = editor.GetSize();

            int cropFromTop = CropFromTop();

            int cropFromBottom  = CropFromBottom();

            if (cropFromTop > 0 || cropFromBottom > 0)
            {
                editor.Crop(0, cropFromTop, width, height - cropFromTop - cropFromBottom);
                image = editor.GetUpdatedImage();
            }
            string projectRootDirectory = Path.GetDirectoryName(AppDomain.CurrentDomain.BaseDirectory)!;
            string outputDirectory = Path.GetFullPath(Path.Combine(projectRootDirectory, relativeOutDirectory));
            if (!Directory.Exists(outputDirectory) )
            {
                Directory.CreateDirectory(outputDirectory);
                Console.WriteLine("Output and Diff directory created");
            }
            image.Save(outputDirectory, name);
            //Compare(name, image);
        }


        protected virtual byte[] TakeScreenshotInternal()
        {
            return  _app.Screenshot() ?? throw new InvalidOperationException("Screenshot failed");
        }
        protected virtual int CropFromTop()
        {
            int cropFromTop = 0;
            return cropFromTop;
        }
        protected virtual int CropFromBottom()
        {
            int cropFromBottom = 0;
            return cropFromBottom;
        }
        protected virtual double diffPercentage1(string expected, string actual, string diffPath, string name)
        {
            double diff = 0.0 ;
            return diff;
        }
    }
}
