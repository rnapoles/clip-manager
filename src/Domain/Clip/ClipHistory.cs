using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using ClipManager.Models;

namespace ClipManager
{
    /// <summary>
    /// Manages the collection of clipboard items with size limits and search functionality
    /// </summary>
    public class ClipHistory
    {
        private readonly List<ClipItem> _clips;
        private readonly List<ClipItem> _fixedClips;
        private int _maxClipCount;
        private int _changesSinceLastSave;

        /// <summary>
        /// Event raised when the history should be auto-saved (every 10 changes)
        /// </summary>
        public event EventHandler AutoSaveRequested;

        /// <summary>
        /// Event raised when the history is modified (add, remove, move, update, clear)
        /// </summary>
        public event EventHandler Changed;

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
            _fixedClips = new List<ClipItem>();
            _changesSinceLastSave = 0;
        }

        /// <summary>
        /// Adds a clip to the history, enforcing the maximum clip count by removing oldest items
        /// Prevents duplicate clips from being added - if duplicate exists, moves it to top
        /// </summary>
        /// <param name="item">The clip item to add</param>
        public void AddClip(ClipItem item)
        {
            if (item == null)
            {
                throw new ArgumentNullException("item");
            }

            // Check for duplicates across entire history
            for (int i = 0; i < _clips.Count; i++)
            {
                if (IsDuplicate(_clips[i], item))
                {
                    // Found duplicate - move it to the top (most recent position)
                    ClipItem existingClip = _clips[i];
                    _clips.RemoveAt(i);
                    _clips.Add(existingClip);
                    
                    // Track changes for auto-save
                    _changesSinceLastSave++;
                    if (_changesSinceLastSave >= 10)
                    {
                        _changesSinceLastSave = 0;
                        OnAutoSaveRequested();
                    }
                    
                    OnChanged();
                    return;
                }
            }

            // No duplicate found - add new clip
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
            
            OnChanged();
        }

        /// <summary>
        /// Checks if two clip items are duplicates
        /// </summary>
        /// <param name="clip1">First clip item</param>
        /// <param name="clip2">Second clip item</param>
        /// <returns>True if clips are duplicates, false otherwise</returns>
        private bool IsDuplicate(ClipItem clip1, ClipItem clip2)
        {
            // Different content types are never duplicates
            if (clip1.ContentType != clip2.ContentType)
            {
                return false;
            }

            if (clip1.ContentType == ClipContentType.Text)
            {
                // Compare text content
                return string.Equals(clip1.TextContent, clip2.TextContent, StringComparison.Ordinal);
            }
            else if (clip1.ContentType == ClipContentType.Bitmap)
            {
                // Compare bitmap byte arrays
                return AreBitmapsEqual(clip1.BitmapContent, clip2.BitmapContent);
            }

            int hash1 = clip1.GetHashCode();
            int hash2 = clip2.GetHashCode();

            return hash1 == hash2;
        }

        /// <summary>
        /// Compares two byte arrays for equality
        /// </summary>
        /// <param name="array1">First byte array</param>
        /// <param name="array2">Second byte array</param>
        /// <returns>True if arrays are equal, false otherwise</returns>
        private bool AreBitmapsEqual(byte[] array1, byte[] array2)
        {
            if (array1 == null && array2 == null)
            {
                return true;
            }

            if (array1 == null || array2 == null)
            {
                return false;
            }

            if (array1.Length != array2.Length)
            {
                return false;
            }

            for (int i = 0; i < array1.Length; i++)
            {
                if (array1[i] != array2[i])
                {
                    return false;
                }
            }

            return true;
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
            OnChanged();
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
        /// Moves a clip to the top of the history (most recent position)
        /// </summary>
        /// <param name="clip">The clip to move to the top</param>
        public void MoveToTop(ClipItem clip)
        {
            if (clip == null)
            {
                return;
            }

            // Find the clip in the list by comparing content
            int index = -1;
            for (int i = 0; i < _clips.Count; i++)
            {
                if (IsDuplicate(_clips[i], clip))
                {
                    index = i;
                    break;
                }
            }

            // If found, remove it and add it to the end (most recent position)
            if (index >= 0)
            {
                ClipItem existingClip = _clips[index];
                _clips.RemoveAt(index);
                _clips.Add(existingClip);
                
                // Track changes for auto-save
                _changesSinceLastSave++;
                if (_changesSinceLastSave >= 10)
                {
                    _changesSinceLastSave = 0;
                    OnAutoSaveRequested();
                }
                
                OnChanged();
            }
        }

        /// <summary>
        /// Moves a clip to the bottom of the history (oldest position)
        /// </summary>
        /// <param name="clip">The clip to move to the bottom</param>
        public void MoveToBottom(ClipItem clip)
        {
            if (clip == null)
            {
                return;
            }

            // Find the clip in the list by comparing content
            int index = -1;
            for (int i = 0; i < _clips.Count; i++)
            {
                if (IsDuplicate(_clips[i], clip))
                {
                    index = i;
                    break;
                }
            }

            // If found, remove it and add it to the beginning (oldest position)
            if (index >= 0)
            {
                ClipItem existingClip = _clips[index];
                _clips.RemoveAt(index);
                _clips.Insert(0, existingClip);
                
                // Track changes for auto-save
                _changesSinceLastSave++;
                if (_changesSinceLastSave >= 10)
                {
                    _changesSinceLastSave = 0;
                    OnAutoSaveRequested();
                }
                
                OnChanged();
            }
        }

        /// <summary>
        /// Moves a clip up by one position (towards more recent)
        /// </summary>
        /// <param name="clip">The clip to move up</param>
        /// <returns>True if the clip was moved, false if already at top or not found</returns>
        public bool MoveUpOne(ClipItem clip)
        {
            if (clip == null)
            {
                return false;
            }

            // Find the clip in the list by comparing content
            int index = -1;
            for (int i = 0; i < _clips.Count; i++)
            {
                if (IsDuplicate(_clips[i], clip))
                {
                    index = i;
                    break;
                }
            }

            // If found and not already at the top (end of list)
            if (index >= 0 && index < _clips.Count - 1)
            {
                ClipItem existingClip = _clips[index];
                _clips.RemoveAt(index);
                _clips.Insert(index + 1, existingClip);
                
                // Track changes for auto-save
                _changesSinceLastSave++;
                if (_changesSinceLastSave >= 10)
                {
                    _changesSinceLastSave = 0;
                    OnAutoSaveRequested();
                }
                
                OnChanged();
                return true;
            }

            return false;
        }

        /// <summary>
        /// Moves a clip down by one position (towards older)
        /// </summary>
        /// <param name="clip">The clip to move down</param>
        /// <returns>True if the clip was moved, false if already at bottom or not found</returns>
        public bool MoveDownOne(ClipItem clip)
        {
            if (clip == null)
            {
                return false;
            }

            // Find the clip in the list by comparing content
            int index = -1;
            for (int i = 0; i < _clips.Count; i++)
            {
                if (IsDuplicate(_clips[i], clip))
                {
                    index = i;
                    break;
                }
            }

            // If found and not already at the bottom (beginning of list)
            if (index > 0)
            {
                ClipItem existingClip = _clips[index];
                _clips.RemoveAt(index);
                _clips.Insert(index - 1, existingClip);
                
                // Track changes for auto-save
                _changesSinceLastSave++;
                if (_changesSinceLastSave >= 10)
                {
                    _changesSinceLastSave = 0;
                    OnAutoSaveRequested();
                }
                
                OnChanged();
                return true;
            }

            return false;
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

        /// <summary>
        /// Raises the Changed event
        /// </summary>
        protected virtual void OnChanged()
        {
            if (Changed != null)
            {
                Changed(this, EventArgs.Empty);
            }
        }

        /// <summary>
        /// Removes a specific clip from the history
        /// </summary>
        /// <param name="clip">The clip to remove</param>
        /// <returns>True if the clip was found and removed, false otherwise</returns>
        public bool RemoveClip(ClipItem clip)
        {
            if (clip == null)
            {
                return false;
            }

            // Find the clip in the list by comparing content
            int index = -1;
            for (int i = 0; i < _clips.Count; i++)
            {
                if (IsDuplicate(_clips[i], clip))
                {
                    index = i;
                    break;
                }
            }

            // If found, remove it
            if (index >= 0)
            {
                _clips.RemoveAt(index);
                
                // Track changes for auto-save
                _changesSinceLastSave++;
                if (_changesSinceLastSave >= 10)
                {
                    _changesSinceLastSave = 0;
                    OnAutoSaveRequested();
                }
                
                OnChanged();
                return true;
            }

            return false;
        }

        /// <summary>
        /// Removes multiple clips from the history
        /// </summary>
        /// <param name="clips">The clips to remove</param>
        /// <returns>The number of clips successfully removed</returns>
        public int RemoveClips(System.Collections.Generic.List<ClipItem> clips)
        {
            if (clips == null || clips.Count == 0)
            {
                return 0;
            }

            int removedCount = 0;
            
            foreach (var clip in clips)
            {
                if (RemoveClip(clip))
                {
                    removedCount++;
                }
            }
            
            return removedCount;
        }

        /// <summary>
        /// Checks if the history contains any clips of a specific content type
        /// </summary>
        /// <param name="contentType">The content type to check for</param>
        /// <returns>True if at least one clip of the specified type exists, false otherwise</returns>
        public bool HasClipType(ClipContentType contentType)
        {
            return _clips.Any(clip => clip.ContentType == contentType);
        }

        /// <summary>
        /// Removes all clips of a specific content type from the history
        /// </summary>
        /// <param name="contentType">The content type to remove</param>
        /// <returns>The number of clips removed</returns>
        public int RemoveClipsByType(ClipContentType contentType)
        {
            int removedCount = 0;
            
            // Iterate backwards to safely remove items while iterating
            for (int i = _clips.Count - 1; i >= 0; i--)
            {
                if (_clips[i].ContentType == contentType)
                {
                    _clips.RemoveAt(i);
                    removedCount++;
                }
            }
            
            // Track changes for auto-save if any clips were removed
            if (removedCount > 0)
            {
                _changesSinceLastSave++;
                if (_changesSinceLastSave >= 10)
                {
                    _changesSinceLastSave = 0;
                    OnAutoSaveRequested();
                }
                
                OnChanged();
            }
            
            return removedCount;
        }

        /// <summary>
        /// Updates the text content of a specific clip
        /// </summary>
        /// <param name="clip">The clip to update</param>
        /// <param name="newTextContent">The new text content</param>
        /// <returns>True if the clip was found and updated, false otherwise</returns>
        public bool UpdateClipText(ClipItem clip, string newTextContent)
        {
            if (clip == null || clip.ContentType != ClipContentType.Text)
            {
                return false;
            }

            // Find the clip in the list by comparing content
            int index = -1;
            for (int i = 0; i < _clips.Count; i++)
            {
                if (IsDuplicate(_clips[i], clip))
                {
                    index = i;
                    break;
                }
            }

            // If found, update its text content
            if (index >= 0)
            {
                _clips[index].TextContent = newTextContent;
                
                // Track changes for auto-save
                _changesSinceLastSave++;
                if (_changesSinceLastSave >= 10)
                {
                    _changesSinceLastSave = 0;
                    OnAutoSaveRequested();
                }
                
                OnChanged();
                return true;
            }

            return false;
        }
        /// <summary>
        /// Checks if the history contains any empty clips
        /// </summary>
        /// <returns>True if at least one empty clip exists, false otherwise</returns>
        public bool HasEmptyClips()
        {
            return _clips.Any(clip => clip.IsContentEmpty);
        }

        /// <summary>
        /// Removes all empty clips from the history
        /// </summary>
        /// <returns>The number of clips removed</returns>
        public int RemoveEmptyClips()
        {
            int removedCount = 0;
            
            // Iterate backwards to safely remove items while iterating
            for (int i = _clips.Count - 1; i >= 0; i--)
            {
                if (_clips[i].IsContentEmpty)
                {
                    _clips.RemoveAt(i);
                    removedCount++;
                }
            }
            
            // Track changes for auto-save if any clips were removed
            if (removedCount > 0)
            {
                _changesSinceLastSave++;
                if (_changesSinceLastSave >= 10)
                {
                    _changesSinceLastSave = 0;
                    OnAutoSaveRequested();
                }
                
                OnChanged();
            }
            
            return removedCount;
        }

        // ─── Fixed Clips API ───────────────────────────────────────────

        /// <summary>
        /// Gets the number of fixed clips
        /// </summary>
        public int CountFixedClips
        {
            get { return _fixedClips.Count; }
        }

        /// <summary>
        /// Returns true if there is at least one fixed clip
        /// </summary>
        public bool HasFixedClips()
        {
            return _fixedClips.Count > 0;
        }

        /// <summary>
        /// Adds a fixed clip, deduplicating by TextContent (case-sensitive)
        /// </summary>
        /// <param name="item">The clip item to pin</param>
        /// <returns>True if added, false if duplicate was rejected</returns>
        public bool AddFixedClip(ClipItem item)
        {
            if (item == null)
            {
                throw new ArgumentNullException("item");
            }

            // Reject duplicate TextContent
            foreach (ClipItem existing in _fixedClips)
            {
                if (string.Equals(existing.TextContent, item.TextContent, StringComparison.Ordinal))
                {
                    return false;
                }
            }

            _changesSinceLastSave++;
            if (_changesSinceLastSave >= 10)
            {
                _changesSinceLastSave = 0;
                OnAutoSaveRequested();
            }
            
            _fixedClips.Add(item);
            return true;
        }

        /// <summary>
        /// Returns a copy of all fixed clips in insertion order
        /// </summary>
        public List<ClipItem> GetFixedClips()
        {
            return new List<ClipItem>(_fixedClips);
        }

        /// <summary>
        /// Returns a fixed clip by 0-based index
        /// </summary>
        public ClipItem GetFixedClip(int index)
        {
            if (index < 0 || index >= _fixedClips.Count)
            {
                throw new ArgumentOutOfRangeException("index", "Index is out of range");
            }
            return _fixedClips[index];
        }

        /// <summary>
        /// Removes a fixed clip by reference-equality or TextContent match
        /// </summary>
        /// <returns>True if removed, false if not found</returns>
        public bool RemoveFixedClip(ClipItem item)
        {
            if (item == null)
            {
                return false;
            }

            // Try reference equality first
            if (_fixedClips.Remove(item))
            {
                return true;
            }

            // Fall back to TextContent match
            var hasChanges = false;
            for (int i = 0; i < _fixedClips.Count; i++)
            {
                if (string.Equals(_fixedClips[i].TextContent, item.TextContent, StringComparison.Ordinal))
                {
                    _fixedClips.RemoveAt(i);
                    hasChanges = true;
                    break;
                }
            }

            if(hasChanges){
	            _changesSinceLastSave++;
	            if (_changesSinceLastSave >= 10)
	            {
	                _changesSinceLastSave = 0;
	                OnAutoSaveRequested();
	            }
            }
            	

            return hasChanges;
        }

        /// <summary>
        /// Updates the TextContent of a fixed clip
        /// </summary>
        /// <returns>True if found and updated, false otherwise</returns>
        public bool UpdateFixedClipText(ClipItem item, string newTextContent)
        {
            if (item == null)
            {
                return false;
            }

            // Locate by reference
            int index = _fixedClips.IndexOf(item);
            if (index < 0)
            {
                // Fall back to TextContent match
                for (int i = 0; i < _fixedClips.Count; i++)
                {
                    if (string.Equals(_fixedClips[i].TextContent, item.TextContent, StringComparison.Ordinal))
                    {
                        index = i;
                        break;
                    }
                }
            }

            if (index < 0)
            {
                return false;
            }

            _changesSinceLastSave++;
            if (_changesSinceLastSave >= 10)
            {
                _changesSinceLastSave = 0;
                OnAutoSaveRequested();
            }
            
            _fixedClips[index].TextContent = newTextContent;
            return true;
        }

        /// <summary>
        /// Clears all fixed clips
        /// </summary>
        public void ClearFixedClips()
        {
            _fixedClips.Clear();
        }

        /// <summary>
        /// Moves a fixed clip to a new position in the list
        /// </summary>
        /// <param name="item">The clip item to move</param>
        /// <param name="newIndex">The target index (0-based)</param>
        /// <returns>True if moved, false if item not found or index invalid</returns>
        public bool MoveFixedClip(ClipItem item, int newIndex)
        {
            if (item == null || newIndex < 0 || newIndex >= _fixedClips.Count)
            {
                return false;
            }

            // Find the item
            int currentIndex = _fixedClips.IndexOf(item);
            if (currentIndex < 0)
            {
                // Fall back to TextContent match
                for (int i = 0; i < _fixedClips.Count; i++)
                {
                    if (string.Equals(_fixedClips[i].TextContent, item.TextContent, StringComparison.Ordinal))
                    {
                        currentIndex = i;
                        break;
                    }
                }
            }

            if (currentIndex < 0 || currentIndex == newIndex)
            {
                return false;
            }

            // Move the item
            ClipItem clipToMove = _fixedClips[currentIndex];
            _fixedClips.RemoveAt(currentIndex);
            _fixedClips.Insert(newIndex, clipToMove);

            _changesSinceLastSave++;
            if (_changesSinceLastSave >= 10)
            {
                _changesSinceLastSave = 0;
                OnAutoSaveRequested();
            }

            return true;
        }
    }
}
