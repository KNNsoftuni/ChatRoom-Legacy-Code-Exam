using System.Threading.Tasks;

using ChatRoom.Services.Models;

namespace ChatRoom.Services.Contracts
{
    public interface IMessageService
    {
        Task<RoomOperationStatus> CreateAsync(int roomId, string userId, string content);
    }
}
