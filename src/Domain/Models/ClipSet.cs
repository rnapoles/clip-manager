using System;
using System.Collections.Generic;

namespace ClipManager.Models
{
    /// <summary>
    /// Represents a saved collection of clip items for serialization
    /// </summary>
    public class ClipSet
    {
        public string Name { get; set; }
        public DateTime SavedDate { get; set; }
        public List<ClipItem> Clips { get; set; }
        public List<ClipItem> FixedClips { get; set; }

        public ClipSet()
        {
            Clips = new List<ClipItem>();
            FixedClips = new List<ClipItem>();
            SavedDate = DateTime.Now;
        }

        public ClipSet(string name, List<ClipItem> clips, List<ClipItem> fixedClips = null)
        {
            Name = name;
            Clips = clips ?? new List<ClipItem>();
            FixedClips = fixedClips ?? new List<ClipItem>();
            SavedDate = DateTime.Now;
        }
    }
}
