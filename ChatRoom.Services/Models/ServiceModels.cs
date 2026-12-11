using System.Collections.Generic;

using ChatRoom.Data;

namespace ChatRoom.Services.Models
{
    public class RoomSummary
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public string Owner { get; set; }
    }

    public class RoomDetails
    {
        public int Id { get; set; }

        public string CurrentUser { get; set; }

        public string OwnerId { get; set; }

        public List<MessageDetails> Messages { get; set; } = new List<MessageDetails>();

        public List<string> Members { get; set; } = new List<string>();
    }

    public class MessageDetails
    {
        public string Content { get; set; }

        public string Owner { get; set; }
    }

    public class RoomResult
    {
        public RoomOperationStatus Status { get; set; }

        public int Id { get; set; }

        public string Name { get; set; }

        public string OwnerId { get; set; }
    }

    public class RoomDetailsResult
    {
        public RoomOperationStatus Status { get; set; }

        public RoomDetails Details { get; set; }
    }

    public class MembershipUsersResult
    {
        public RoomOperationStatus Status { get; set; }

        public string RoomName { get; set; }

        public List<ChatUser> Users { get; set; } = new List<ChatUser>();
    }

    public enum RoomOperationStatus
    {
        Success,
        NotFound,
        Forbidden,
        InvalidUser,
        AlreadyMember,
        NotMember
    }
}
