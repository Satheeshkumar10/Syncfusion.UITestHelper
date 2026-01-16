using ImageMagick;
using NUnit.Framework;
using Syncfusion.UITestHelpers.Core;
using Syncfusion.UITestHelpers.NUnit;
using System.Xml.Linq;

namespace Syncfusion.UITestHelpers.Screenshot;

public class iOSScreenshotLicenseHelper : ScreenshotHelperLicenseBase
{
    public iOSScreenshotLicenseHelper(IApp app) : base(app, TestDevice.Android) { }

    string environmentName = "";
    protected override int CropFromTop()
    {
        int cropFromTop = environmentName == "ios-iphonex" ? 90 : 110;
        return cropFromTop;
    }
    protected override int CropFromBottom()
    {
        int cropFromBottom = 40;
        return cropFromBottom;
    }
    }
