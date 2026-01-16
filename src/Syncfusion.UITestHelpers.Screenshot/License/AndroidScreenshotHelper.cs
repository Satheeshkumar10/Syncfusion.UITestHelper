using ImageMagick;
using Syncfusion.UITestHelpers.Core;
using Syncfusion.UITestHelpers.NUnit;

namespace Syncfusion.UITestHelpers.Screenshot;

public class AndroidScreenshotLicenseHelper : ScreenshotHelperLicenseBase
{
    public AndroidScreenshotLicenseHelper(IApp app) : base(app, TestDevice.Android) { }

    protected override int CropFromTop()
    {
        int cropFromTop = 125;
        return cropFromTop;
    }
    protected override int CropFromBottom()
    {
        int cropFromBottom = 125;
        return cropFromBottom;
    }

    
}
