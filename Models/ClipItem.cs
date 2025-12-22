using System;

namespace ClipManager.Models
{
    /// <summary>
    /// Represents a single clipboard entry with content and metadata
    /// </summary>
    public class ClipItem
    {
        public Guid Id { get; set; }
        public ClipContentType ContentType { get; set; }
        public string TextContent { get; set; }
        public byte[] BitmapContent { get; set; }
        public DateTime Timestamp { get; set; }

        public ClipItem()
        {
            Id = Guid.NewGuid();
            Timestamp = DateTime.Now;
        }

        /// <summary>
        /// Returns a preview string for display purposes
        /// </summary>
        /// <param name="maxLength">Maximum length of the preview string</param>
        /// <returns>Preview string</returns>
        public string GetPreview(int maxLength = 50)
        {
            if (ContentType == ClipContentType.Bitmap)
            {
                return "[Image]";
            }

            if (string.IsNullOrEmpty(TextContent))
            {
                return "[Empty]";
            }

            if (TextContent.Length <= maxLength)
            {
                return TextContent;
            }

            return TextContent.Substring(0, maxLength) + "...";
        }
    }
}
