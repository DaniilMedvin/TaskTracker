using TaskTracker.DTOs;
using TaskTracker.Models;

namespace TaskTracker.Mappings
{
    public static class TagMappingExtensions
    {
        public static TagResponse ToResponse(this Tag tag)
            => new TagResponse(tag.Id, tag.Name);
    }
}
