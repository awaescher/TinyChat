namespace TinyChat;

internal static class ClipboardAttachmentHelper
{
	public static Image? GetBitmap(IDataObject data)
	{
#if NET10_0_OR_GREATER
		if (data is ITypedDataObject typedData && typedData.TryGetData<Image>(DataFormats.Bitmap, out var image))
			return image;
#endif

		return data.GetDataPresent(DataFormats.Bitmap) ? data.GetData(DataFormats.Bitmap) as Image : null;
	}

	public static bool ContainsAttachments(IDataObject data)
	{
		return data.GetDataPresent(DataFormats.FileDrop) || data.GetDataPresent(DataFormats.Bitmap);
	}

	public static IDataObject? GetClipboardAttachmentData()
	{
		try
		{
			var data = Clipboard.GetDataObject();
			return data is not null && ContainsAttachments(data) ? data : null;
		}
		catch
		{
			return null;
		}
	}
}
