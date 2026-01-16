using ImageMagick;
using Syncfusion.UITestHelpers.Core;
using Syncfusion.UITestHelpers.NUnit;
using System.Drawing.Imaging;
using System.Drawing;

namespace Syncfusion.UITestHelpers.Screenshot;

public class WindowsScreenshotLicenseHelper : ScreenshotHelperLicenseBase
{
    public WindowsScreenshotLicenseHelper(IApp app) : base(app, TestDevice.Windows) { }

    protected override int CropFromTop()
    {
        int cropFromTop = 0;
        return cropFromTop;
    }
    protected override int CropFromBottom()
    {
        int cropFromBottom = 0;
        return cropFromBottom;
    }

}
