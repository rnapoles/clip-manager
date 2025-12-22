using System;
using System.Collections.Generic;
using System.Linq;
using ClipManager.Models;

namespace ClipManager
{
    /// <summary>
    /// Manages the collection of clipboard items with size limits and search functionality
    /// </summary>
    public class ClipHistory
    {
        private readonly List<ClipItem> _clips;
        private int _maxClipCount;
        private int _changesSinceLastSave;

        /// <summary>
        /// Event raised when the history should be auto-saved (every 10 changes)
        /// </summary>
        public event EventHandler AutoSaveRequested;

        /// <summary>
        /// Initializes a new instance of ClipHistory with the specified maximum clip count
        /// </summary>
        /// <param name="maxClipCount">Maximum number of clips to retain</param>
        public ClipHistory(int maxClipCount)
        {
            if (maxClipCount <= 0)
            {
                throw new ArgumentException("Maximum clip count must be greater than zero", "maxClipCount");
            }

            _maxClipCount = maxClipCount;
            _clips = new List<ClipItem>();
            _changesSinceLastSave = 0;
        }

        /// <summary>
        /// Adds a clip to the history, enforcing the maximum clip count by removing oldest items
        /// </summary>
        /// <param name="item">The clip item to add</param>
        public void AddClip(ClipItem item)
        {
            if (item == null)
            {
                throw new ArgumentNullException("item");
            }

            // Remove oldest items if we're at capacity
            while (_clips.Count >= _maxClipCount)
            {
                _clips.RemoveAt(0); // Remove the oldest item (first in list)
            }

            _clips.Add(item);
            
            // Track changes for auto-save
            _changesSinceLastSave++;
            if (_changesSinceLastSave >= 10)
            {
                _changesSinceLastSave = 0;
                OnAutoSaveRequested();
            }
        }

        /// <summary>
        /// Returns all clips in reverse chronological order (most recent first)
        /// </summary>
        /// <returns>List of clips ordered by most recent first</returns>
        public List<ClipItem> GetClips()
        {
            // Return a copy in reverse order (most recent first)
            var result = new List<ClipItem>(_clips);
            result.Reverse();
            return result;
        }

        /// <summary>
        /// Retrieves a specific clip by index (0 = most recent)
        /// </summary>
        /// <param name="index">Index of the clip (0-based, where 0 is most recent)</param>
        /// <returns>The clip item at the specified index</returns>
        public ClipItem GetClip(int index)
        {
            if (index < 0 || index >= _clips.Count)
            {
                throw new ArgumentOutOfRangeException("index", "Index is out of range");
            }

            // Convert index to reverse chronological order
            int actualIndex = _clips.Count - 1 - index;
            return _clips[actualIndex];
        }

        /// <summary>
        /// Removes all clips from the history
        /// </summary>
        public void Clear()
        {
            _clips.Clear();
        }

        /// <summary>
        /// Filters clips by text content, returning clips that contain the search text
        /// Bitmap clips are always included in results regardless of search text
        /// </summary>
        /// <param name="searchText">Text to search for in clip content</param>
        /// <returns>List of clips matching the search criteria in reverse chronological order</returns>
        public List<ClipItem> SearchClips(string searchText)
        {
            if (string.IsNullOrEmpty(searchText))
            {
                return GetClips();
            }

            var results = new List<ClipItem>();
            
            // Iterate in reverse chronological order
            for (int i = _clips.Count - 1; i >= 0; i--)
            {
                var clip = _clips[i];
                
                // Always include bitmap clips
                if (clip.ContentType == ClipContentType.Bitmap)
                {
                    results.Add(clip);
                }
                // Include text clips that contain the search text (case-insensitive)
                else if (clip.ContentType == ClipContentType.Text && 
                         clip.TextContent != null && 
                         clip.TextContent.IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    results.Add(clip);
                }
            }

            return results;
        }

        /// <summary>
        /// Gets the current number of clips in the history
        /// </summary>
        public int Count
        {
            get { return _clips.Count; }
        }

        /// <summary>
        /// Sets the maximum clip count and trims history if necessary
        /// </summary>
        /// <param name="maxClipCount">New maximum clip count</param>
        public void SetMaxClipCount(int maxClipCount)
        {
            if (maxClipCount <= 0)
            {
                throw new ArgumentException("Maximum clip count must be greater than zero", "maxClipCount");
            }

            _maxClipCount = maxClipCount;

            // Trim history if current count exceeds new maximum
            // Remove oldest items (from the beginning of the list)
            while (_clips.Count > _maxClipCount)
            {
                _clips.RemoveAt(0);
            }
        }

        /// <summary>
        /// Resets the auto-save change counter (called after manual save)
        /// </summary>
        public void ResetAutoSaveCounter()
        {
            _changesSinceLastSave = 0;
        }

        /// <summary>
        /// Raises the AutoSaveRequested event
        /// </summary>
        protected virtual void OnAutoSaveRequested()
        {
            if (AutoSaveRequested != null)
            {
                AutoSaveRequested(this, EventArgs.Empty);
            }
        }
    }
}
