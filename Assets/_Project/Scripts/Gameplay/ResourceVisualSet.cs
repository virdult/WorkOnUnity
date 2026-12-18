using System;
using Project.Core;
using UnityEngine;

namespace Project.Gameplay
{
    [CreateAssetMenu(fileName = "ResourceVisualSet", menuName = "Project/Resource Visual Set")]
    public sealed class ResourceVisualSet : ScriptableObject
    {
        [Serializable]
        public struct Entry
        {
            public ResourceType type;
            public Sprite dropSprite;
            public Sprite iconSprite;
        }

        [SerializeField] private Entry[] entries = Array.Empty<Entry>();

        public Sprite GetDropSprite(ResourceType type)
        {
            for (int i = 0; i < entries.Length; i++)
            {
                if (entries[i].type == type)
                {
                    return entries[i].dropSprite;
                }
            }

            return null;
        }

        public Sprite GetIconSprite(ResourceType type)
        {
            for (int i = 0; i < entries.Length; i++)
            {
                if (entries[i].type == type)
                {
                    return entries[i].iconSprite;
                }
            }

            return null;
        }
    }
}