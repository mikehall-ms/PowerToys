// Copyright (c) Microsoft Corporation
// The Microsoft Corporation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using Microsoft.PowerToys.Settings.UI.Library;

namespace AdvancedPaste.Models;

// Values are sent as numbers in telemetry events (for example AdvancedPasteFormatClickedEvent),
// so every member has an explicit value. Never change or reuse an existing value; give new members the next unused one.
public enum PasteFormats
{
    [PasteFormatMetadata(
        IsCoreAction = true,
        ResourceId = "PasteAsPlainText",
        IconGlyph = "\uE8E9",
        RequiresAIService = false,
        CanPreview = false,
        SupportedClipboardFormats = ClipboardFormat.Text,
        KernelFunctionDescription = "Takes clipboard text and returns it as it is.")]
    PlainText = 0,

    [PasteFormatMetadata(
        IsCoreAction = true,
        ResourceId = "PasteAsMarkdown",
        IconGlyph = "\ue8a5",
        RequiresAIService = false,
        CanPreview = false,
        SupportedClipboardFormats = ClipboardFormat.Text | ClipboardFormat.Html,
        KernelFunctionDescription = "Takes clipboard text and formats it as markdown text.")]
    Markdown = 1,

    [PasteFormatMetadata(
        IsCoreAction = true,
        ResourceId = "PasteAsJson",
        IconGlyph = "\uE943",
        RequiresAIService = false,
        CanPreview = false,
        SupportedClipboardFormats = ClipboardFormat.Text,
        KernelFunctionDescription = "Takes clipboard text and formats it as JSON text.")]
    Json = 2,

    [PasteFormatMetadata(
        IsCoreAction = true,
        ResourceId = "PasteAsBase64",
        IconGlyph = "\uE8C1",
        IconPathData = "M7,3 H4.5 A2.5,2.5 0 0 0 2,5.5 V10.5 A2.5,2.5 0 0 0 4.5,13 H5 A2.5,2.5 0 0 0 7.5,10.5 V10 A2.5,2.5 0 0 0 5,7.5 H3 V5.5 A1.5,1.5 0 0 1 4.5,4 H7 A0.5,0.5 0 0 0 7,3 Z M3,8.5 H5 A1.5,1.5 0 0 1 6.5,10 V10.5 A1.5,1.5 0 0 1 5,12 H4.5 A1.5,1.5 0 0 1 3,10.5 Z M11.5,5.35 L9.37,9 H11.5 Z M12.13,3.02 C12.35,3.08 12.5,3.27 12.5,3.5 V9 H14 A0.5,0.5 0 0 1 14,10 H12.5 V12.5 A0.5,0.5 0 0 1 11.5,12.5 V10 H8.5 A0.5,0.5 0 0 1 8.07,9.25 L11.57,3.25 C11.68,3.05 11.91,2.96 12.13,3.02 Z",
        RequiresAIService = false,
        CanPreview = false,
        SupportedClipboardFormats = ClipboardFormat.Text | ClipboardFormat.Image | ClipboardFormat.Audio | ClipboardFormat.Video | ClipboardFormat.File,
        KernelFunctionDescription = "Encodes a single copied file (its original bytes), a clipboard image (as PNG), or clipboard text (as UTF-8) as Base64 text.")]
    Base64 = 13,

    [PasteFormatMetadata(
        IsCoreAction = false,
        ResourceId = "FixSpellingAndGrammar",
        IconGlyph = "\uE8E2",
        RequiresAIService = true,
        CanPreview = true,
        SupportedClipboardFormats = ClipboardFormat.Text,
        IPCKey = AdvancedPasteAdditionalActions.PropertyNames.FixSpellingAndGrammar,
        KernelFunctionDescription = "Fixes all spelling and grammar errors in the clipboard text and returns the corrected version.")]
    FixSpellingAndGrammar = 3,

    [PasteFormatMetadata(
        IsCoreAction = false,
        ResourceId = "ImageToText",
        IconGlyph = "\uE91B",
        RequiresAIService = false,
        CanPreview = true,
        SupportedClipboardFormats = ClipboardFormat.Image,
        IPCKey = AdvancedPasteAdditionalActions.PropertyNames.ImageToText,
        KernelFunctionDescription = "Takes an image from the clipboard and extracts text using OCR. This function is intended only for explicit text extraction or OCR requests.")]
    ImageToText = 4,

    [PasteFormatMetadata(
        IsCoreAction = false,
        ResourceId = "PasteAsTxtFile",
        IconGlyph = "\uE8D2",
        RequiresAIService = false,
        CanPreview = false,
        SupportedClipboardFormats = ClipboardFormat.Text | ClipboardFormat.Html,
        IPCKey = AdvancedPastePasteAsFileAction.PropertyNames.PasteAsTxtFile,
        KernelFunctionDescription = "Takes text or HTML data in the clipboard and transforms it to a TXT file.")]
    PasteAsTxtFile = 5,

    [PasteFormatMetadata(
        IsCoreAction = false,
        ResourceId = "PasteAsPngFile",
        IconGlyph = "\uE8B9",
        RequiresAIService = false,
        CanPreview = false,
        SupportedClipboardFormats = ClipboardFormat.Image,
        IPCKey = AdvancedPastePasteAsFileAction.PropertyNames.PasteAsPngFile,
        KernelFunctionDescription = "Takes an image in the clipboard and transforms it to a PNG file.")]
    PasteAsPngFile = 6,

    [PasteFormatMetadata(
        IsCoreAction = false,
        ResourceId = "PasteAsJpgFile",
        IconGlyph = "\uE8B9",
        RequiresAIService = false,
        CanPreview = false,
        SupportedClipboardFormats = ClipboardFormat.Image,
        IPCKey = AdvancedPastePasteAsFileAction.PropertyNames.PasteAsJpgFile,
        KernelFunctionDescription = "Takes an image in the clipboard and transforms it to a JPG (JPEG) file.")]
    PasteAsJpgFile = 12,

    [PasteFormatMetadata(
        IsCoreAction = false,
        ResourceId = "PasteAsHtmlFile",
        IconGlyph = "\uF6FA",
        RequiresAIService = false,
        CanPreview = false,
        SupportedClipboardFormats = ClipboardFormat.Html,
        IPCKey = AdvancedPastePasteAsFileAction.PropertyNames.PasteAsHtmlFile,
        KernelFunctionDescription = "Takes HTML data in the clipboard and transforms it to an HTML file.")]
    PasteAsHtmlFile = 7,

    [PasteFormatMetadata(
        IsCoreAction = false,
        ResourceId = "TranscodeToMp3",
        IconGlyph = "\uE8D6",
        RequiresAIService = false,
        CanPreview = false,
        SupportedClipboardFormats = ClipboardFormat.Audio | ClipboardFormat.Video,
        IPCKey = AdvancedPasteTranscodeAction.PropertyNames.TranscodeToMp3,
        KernelFunctionDescription = "Takes an audio or video file in the clipboard and transcodes it to MP3.")]
    TranscodeToMp3 = 8,

    [PasteFormatMetadata(
        IsCoreAction = false,
        ResourceId = "TranscodeToMp4",
        IconGlyph = "\uE714",
        RequiresAIService = false,
        CanPreview = false,
        SupportedClipboardFormats = ClipboardFormat.Video,
        IPCKey = AdvancedPasteTranscodeAction.PropertyNames.TranscodeToMp4,
        KernelFunctionDescription = "Takes a video file in the clipboard and transcodes it to MP4 (H.264/AAC).")]
    TranscodeToMp4 = 9,

    [PasteFormatMetadata(
        IsCoreAction = false,
        IconGlyph = "\uE945",
        RequiresAIService = true,
        CanPreview = true,
        SupportedClipboardFormats = ClipboardFormat.Text | ClipboardFormat.Html | ClipboardFormat.Audio | ClipboardFormat.Video | ClipboardFormat.Image,
        RequiresPrompt = true)]
    KernelQuery = 10,

    [PasteFormatMetadata(
        IsCoreAction = false,
        IconGlyph = "\uE945",
        RequiresAIService = true,
        CanPreview = true,
        SupportedClipboardFormats = ClipboardFormat.Text | ClipboardFormat.Html | ClipboardFormat.Image,
        KernelFunctionDescription = "Takes user instructions and applies them to the current clipboard content (text or image). Use this function for image analysis, description, or transformation tasks beyond simple OCR.",
        RequiresPrompt = true)]
    CustomTextTransformation = 11,
}
