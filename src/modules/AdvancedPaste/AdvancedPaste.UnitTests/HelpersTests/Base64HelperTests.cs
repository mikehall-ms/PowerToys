// Copyright (c) Microsoft Corporation
// The Microsoft Corporation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

using AdvancedPaste.Helpers;
using AdvancedPaste.UnitTests.Utils;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Windows.ApplicationModel.DataTransfer;
using Windows.Storage;

namespace AdvancedPaste.UnitTests.HelpersTests;

[TestClass]
public sealed class Base64HelperTests
{
    private const long Unlimited = long.MaxValue;

    private string _tempDirectory;

    [TestInitialize]
    public void TestInitialize()
    {
        _tempDirectory = Path.Combine(Path.GetTempPath(), "AdvancedPasteBase64Tests", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(_tempDirectory);
    }

    [TestCleanup]
    public void TestCleanup()
    {
        Directory.Delete(_tempDirectory, recursive: true);
    }

    [TestMethod]
    public async Task TextIsEncodedAsUtf8()
    {
        var package = new DataPackage();
        package.SetText("héllo ✓");

        var bytes = await Base64Helper.GetInputBytesAsync(package.GetView(), Unlimited, CancellationToken.None);

        CollectionAssert.AreEqual(Encoding.UTF8.GetBytes("héllo ✓"), bytes);
    }

    [TestMethod]
    public async Task BitmapIsPreferredOverTextAndEncodedAsPng()
    {
        var package = await ResourceUtils.GetImageAssetAsDataPackageAsync("image_with_text_example.png");
        package.SetText("alt text");

        var bytes = await Base64Helper.GetInputBytesAsync(package.GetView(), Unlimited, CancellationToken.None);

        byte[] pngSignature = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A];
        CollectionAssert.AreEqual(pngSignature, bytes.Take(pngSignature.Length).ToArray());
    }

    [TestMethod]
    public async Task SingleFileIsEncodedByteForByteEvenWhenTextIsPresent()
    {
        byte[] content = [0x00, 0xFF, 0x10, 0x80, 0x7F];
        var file = await CreateFileAsync("data.bin", content);
        var package = new DataPackage();
        package.SetStorageItems([file]);
        package.SetText(file.Path);

        var bytes = await Base64Helper.GetInputBytesAsync(package.GetView(), Unlimited, CancellationToken.None);

        CollectionAssert.AreEqual(content, bytes);
    }

    [TestMethod]
    public async Task MultipleFilesAreRejectedEvenWhenTextIsPresent()
    {
        var package = new DataPackage();
        package.SetStorageItems([await CreateFileAsync("a.bin", [1]), await CreateFileAsync("b.bin", [2])]);
        package.SetText("a.bin b.bin");

        await AssertRejectedAsync(package, Unlimited, Base64Helper.InputRejectionReason.NotASingleFile);
    }

    [TestMethod]
    public async Task FolderIsRejected()
    {
        var package = new DataPackage();
        package.SetStorageItems([await StorageFolder.GetFolderFromPathAsync(_tempDirectory)]);

        await AssertRejectedAsync(package, Unlimited, Base64Helper.InputRejectionReason.NotASingleFile);
    }

    [TestMethod]
    public async Task InputAtTheLimitIsAcceptedAndLargerInputIsRejected()
    {
        var file = await CreateFileAsync("limit.bin", new byte[8]);
        var filePackage = new DataPackage();
        filePackage.SetStorageItems([file]);
        var textPackage = new DataPackage();
        textPackage.SetText("12345678");

        Assert.AreEqual(8, (await Base64Helper.GetInputBytesAsync(filePackage.GetView(), 8, CancellationToken.None)).Length);
        Assert.AreEqual(8, (await Base64Helper.GetInputBytesAsync(textPackage.GetView(), 8, CancellationToken.None)).Length);

        await AssertRejectedAsync(filePackage, 7, Base64Helper.InputRejectionReason.TooLarge);
        await AssertRejectedAsync(textPackage, 7, Base64Helper.InputRejectionReason.TooLarge);
    }

    [TestMethod]
    public async Task EmptyClipboardIsRejected()
    {
        await AssertRejectedAsync(new DataPackage(), Unlimited, Base64Helper.InputRejectionReason.NoSupportedContent);
    }

    [TestMethod]
    public void MaxInputSizeIsClampedToSupportedRange()
    {
        Assert.AreEqual(1L * 1024 * 1024, Base64Helper.GetMaxInputBytes(0));
        Assert.AreEqual(10L * 1024 * 1024, Base64Helper.GetMaxInputBytes(10));
        Assert.AreEqual(100L * 1024 * 1024, Base64Helper.GetMaxInputBytes(int.MaxValue));
    }

    private static async Task AssertRejectedAsync(DataPackage package, long maxInputBytes, Base64Helper.InputRejectionReason expectedReason)
    {
        var exception = await Assert.ThrowsExactlyAsync<Base64Helper.InputRejectedException>(
            () => Base64Helper.GetInputBytesAsync(package.GetView(), maxInputBytes, CancellationToken.None));

        Assert.AreEqual(expectedReason, exception.Reason);
    }

    private async Task<StorageFile> CreateFileAsync(string name, byte[] content)
    {
        var path = Path.Combine(_tempDirectory, name);
        await File.WriteAllBytesAsync(path, content);
        return await StorageFile.GetFileFromPathAsync(path);
    }
}
