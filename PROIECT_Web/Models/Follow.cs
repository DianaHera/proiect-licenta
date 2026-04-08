using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FoodWorld.Models
{
    public class Follow
    {
        // Composite key FollowerId + FolloweeId (configurăm în OnModelCreating)
        public string FollowerId { get; set; } = default!;
        public ApplicationUser Follower { get; set; } = default!;

        public string FolloweeId { get; set; } = default!;
        public ApplicationUser Followee { get; set; } = default!;

        public DateTime FollowedAt { get; set; } = DateTime.UtcNow;
    }
}
