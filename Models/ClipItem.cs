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
        public string DisplayLabel { get; set; }
        public byte[] BitmapContent { get; set; }
        public string[] FileListContent { get; set; }
        public DateTime Timestamp { get; set; }

        public ClipItem()
        {
            Id = Guid.NewGuid();
            Timestamp = DateTime.Now;
            ContentType = ClipContentType.Text;
        }

        /// <summary>
        /// Returns a preview string for display purposes
        /// Removes newlines, tabs, and control characters to prevent UI breaking
        /// </summary>
        /// <param name="maxLength">Maximum length of the preview string</param>
        /// <returns>Preview string sanitized for menu display</returns>
        public string GetPreview(int maxLength = 50)
        {
            if (ContentType == ClipContentType.Bitmap)
            {
                return "[Image]";
            }

            if (ContentType == ClipContentType.FileList)
            {
                if (FileListContent == null || FileListContent.Length == 0)
                {
                    return "[Empty File List]";
                }
                
                if (FileListContent.Length == 1)
                {
                    return "[File: " + System.IO.Path.GetFileName(FileListContent[0]) + "]";
                }
                
                return "[" + FileListContent.Length + " Files]";
            }

            if (string.IsNullOrEmpty(TextContent))
            {
                return "[Empty]";
            }

            // Sanitize the text: remove newlines, carriage returns, tabs, and control characters
            string sanitized = TextContent;
            
            // Replace newlines and carriage returns with spaces
            sanitized = sanitized.Replace("\r\n", " ");
            sanitized = sanitized.Replace("\n", " ");
            sanitized = sanitized.Replace("\r", " ");
            sanitized = sanitized.Replace("\t", " ");
            
            // Remove other control characters (ASCII 0-31 except space)
            char[] chars = sanitized.ToCharArray();
            for (int i = 0; i < chars.Length; i++)
            {
                if (char.IsControl(chars[i]) && chars[i] != ' ')
                {
                    chars[i] = ' ';
                }
            }
            sanitized = new string(chars);
            
            // Collapse multiple spaces into single space
            while (sanitized.Contains("  "))
            {
                sanitized = sanitized.Replace("  ", " ");
            }
            
            // Trim leading and trailing spaces
            sanitized = sanitized.Trim();
            
            // If empty after sanitization, return placeholder
            if (string.IsNullOrEmpty(sanitized))
            {
                return "[Empty]";
            }
            
            // Truncate if necessary and add ellipsis
            if (sanitized.Length <= maxLength)
            {
                return sanitized;
            }

            return sanitized.Substring(0, maxLength) + "...";
        }

        /// <summary>
        /// Returns a text placeholder for bitmap content
        /// </summary>
        /// <returns>Text placeholder string</returns>
        public string GetBitmapPlaceholder()
        {
            return "[Bitmap Image]";
        }

        public override string ToString()
        {
        	return this.GetPreview();
        }
        
        /// <summary>
        /// Checks if the clip content is considered empty
        /// </summary>
        public bool IsContentEmpty
        {
            get
            {
                if (ContentType == ClipContentType.Bitmap)
                {
                    return BitmapContent == null || BitmapContent.Length == 0;
                }

                if (ContentType == ClipContentType.FileList)
                {
                    return FileListContent == null || FileListContent.Length == 0;
                }

                if (string.IsNullOrEmpty(TextContent))
                {
                    return true;
                }

                // Check if text is only whitespace or control characters
                foreach (char c in TextContent)
                {
                    if (!char.IsWhiteSpace(c) && !char.IsControl(c))
                    {
                        return false;
                    }
                }

                return true;
            }
        }
    }
}
