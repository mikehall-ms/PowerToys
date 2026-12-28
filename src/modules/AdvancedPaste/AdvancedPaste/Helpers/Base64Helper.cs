// Copyright (c) Microsoft Corporation
// The Microsoft Corporation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Globalization;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

using AdvancedPaste.Models;
using ManagedCommon;
using Microsoft.PowerToys.Settings.UI.Library;
using Windows.ApplicationModel.DataTransfer;
using Windows.Storage;

namespace AdvancedPaste.Helpers;

internal static class Base64Helper
{
    private const long BytesPerMiB = 1024 * 1024;

    internal enum InputRejectionReason
    {
        NoSupportedContent,
        NotASingleFile,
        TooLarge,
    }

    internal sealed class InputRejectedException(InputRejectionReason reason) : Exception(reason.ToString())
    {
        public InputRejectionReason Reason { get; } = reason;
    }

    internal static long GetMaxInputBytes(int maxInputSizeMiB) =>
        Math.Clamp(maxInputSizeMiB, AdvancedPasteProperties.MinPasteAsBase64MaxInputSizeMiB, AdvancedPasteProperties.MaxPasteAsBase64MaxInputSizeMiB) * BytesPerMiB;

    internal static async Task<DataPackage> ToBase64Async(DataPackageView clipboardData, int maxInputSizeMiB, CancellationToken cancellationToken)
    {
        Logger.LogTrace();

        byte[] input;
        try
        {
            input = await GetInputBytesAsync(clipboardData, GetMaxInputBytes(maxInputSizeMiB), cancellationToken);
        }
        catch (InputRejectedException ex)
        {
            throw new PasteActionException(GetRejectionMessage(ex.Reason, maxInputSizeMiB), ex);
        }

        return DataPackageHelpers.CreateFromText(Convert.ToBase64String(input));
    }

    /// <summary>
    /// Selects the bytes to encode. A copied file selection takes priority, then a bitmap (encoded as PNG), then plain text (UTF-8).
    /// A file selection that is not exactly one regular file is rejected rather than falling back to its text representation (its path).
    /// </summary>
    internal static async Task<byte[]> GetInputBytesAsync(DataPackageView clipboardData, long maxInputBytes, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(clipboardData);

        if (clipboardData.Contains(StandardDataFormats.StorageItems))
        {
            var storageItems = await clipboardData.GetStorageItemsAsync();
            if (storageItems.Count != 1 || storageItems[0] is not StorageFile file)
            {
                throw new InputRejectedException(InputRejectionReason.NotASingleFile);
            }

            using var fileStream = await file.OpenStreamForReadAsync();
            return await ReadWithLimitAsync(fileStream, maxInputBytes, cancellationToken);
        }

        if (clipboardData.Contains(StandardDataFormats.Bitmap))
        {
            var pngBytes = await clipboardData.GetImageAsPngBytesAsync();
            if (pngBytes != null)
            {
                return EnsureWithinLimit(pngBytes, maxInputBytes);
            }
        }

        if (clipboardData.Contains(StandardDataFormats.Text))
        {
            var text = await clipboardData.GetTextAsync();
            if (!string.IsNullOrEmpty(text))
            {
                if ((long)text.Length > maxInputBytes)
                {
                    // Every UTF-16 char encodes to at least one UTF-8 byte; avoid allocating for oversized text.
                    throw new InputRejectedException(InputRejectionReason.TooLarge);
                }

                return EnsureWithinLimit(Encoding.UTF8.GetBytes(text), maxInputBytes);
            }
        }

        throw new InputRejectedException(InputRejectionReason.NoSupportedContent);
    }

    private static byte[] EnsureWithinLimit(byte[] bytes, long maxInputBytes) =>
        bytes.LongLength <= maxInputBytes ? bytes : throw new InputRejectedException(InputRejectionReason.TooLarge);

    private static async Task<byte[]> ReadWithLimitAsync(Stream stream, long maxInputBytes, CancellationToken cancellationToken)
    {
        if (stream.CanSeek && stream.Length > maxInputBytes)
        {
            throw new InputRejectedException(InputRejectionReason.TooLarge);
        }

        // Also enforce the limit while reading, in case the stream length is unknown or the file grows.
        using var memoryStream = new MemoryStream();
        var buffer = new byte[81920];
        int bytesRead;
        while ((bytesRead = await stream.ReadAsync(buffer, cancellationToken)) > 0)
        {
            if (memoryStream.Length + bytesRead > maxInputBytes)
            {
                throw new InputRejectedException(InputRejectionReason.TooLarge);
            }

            memoryStream.Write(buffer, 0, bytesRead);
        }

        return memoryStream.ToArray();
    }

    private static string GetRejectionMessage(InputRejectionReason reason, int maxInputSizeMiB)
    {
        var resourceLoader = ResourceLoaderInstance.ResourceLoader;

        return reason switch
        {
            InputRejectionReason.NotASingleFile => resourceLoader.GetString("PasteAsBase64_SingleFileRequired"),
            InputRejectionReason.TooLarge => string.Format(
                CultureInfo.CurrentCulture,
                resourceLoader.GetString("PasteAsBase64_InputTooLarge"),
                GetMaxInputBytes(maxInputSizeMiB) / BytesPerMiB),
            _ => resourceLoader.GetString("ClipboardEmptyWarning"),
        };
    }
}
