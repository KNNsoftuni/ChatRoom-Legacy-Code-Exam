using System.Linq;
using System.Threading.Tasks;

using ChatRoom.Services;
using ChatRoom.Services.Contracts;
using ChatRoom.Services.Models;

using Microsoft.EntityFrameworkCore;

using NUnit.Framework;

namespace ChatRoom.Tests
{
    [TestFixture]
    public class ChatServiceTests : UnitTestsBase
    {
        private IRoomService roomService;

        [SetUp]
        public void SetUp()
        {
            this.roomService = new RoomService(this.dbContext);
        }

        [Test]
        public async Task GetDetailsAsync_WhenUserIsMember_ReturnsRoomDetails()
        {
            RoomDetailsResult result = await this.roomService.GetDetailsAsync(
                this.testDb.LondonChatRoom.Id,
                this.testDb.GuestUser.Id);

            Assert.That(result.Status, Is.EqualTo(RoomOperationStatus.Success));
            Assert.That(result.Details.Id, Is.EqualTo(this.testDb.LondonChatRoom.Id));
            Assert.That(result.Details.CurrentUser, Is.EqualTo(this.testDb.GuestUser.UserName));
            Assert.That(result.Details.OwnerId, Is.EqualTo(this.testDb.GuestUser.Id));
            Assert.That(result.Details.Members, Does.Contain(this.testDb.GuestUserTwo.UserName));
        }

        [Test]
        public async Task CreateAsync_CreatesRoomAndOwnerMembership()
        {
            int roomId = await this.roomService.CreateAsync("New room", this.testDb.UserMaria.Id);

            this.dbContext.ChangeTracker.Clear();
            Data.ChatRoom room = await this.dbContext.ChatRooms
                .Include(chatRoom => chatRoom.Members)
                .SingleAsync(chatRoom => chatRoom.Id == roomId);

            Assert.That(room.Name, Is.EqualTo("New room"));
            Assert.That(room.OwnerId, Is.EqualTo(this.testDb.UserMaria.Id));
            Assert.That(room.Members, Has.Count.EqualTo(1));
            Assert.That(room.Members.Single().ChatUserId, Is.EqualTo(this.testDb.UserMaria.Id));
        }

        [Test]
        public async Task DeleteAsync_WhenOwnerDeletesRoom_RemovesRoom()
        {
            int roomId = this.testDb.LondonChatRoom.Id;
            RoomOperationStatus status = await this.roomService.DeleteAsync(roomId, this.testDb.GuestUser.Id);

            this.dbContext.ChangeTracker.Clear();
            bool roomExists = await this.dbContext.ChatRooms.AnyAsync(room => room.Id == roomId);

            Assert.That(status, Is.EqualTo(RoomOperationStatus.Success));
            Assert.That(roomExists, Is.False);
        }

        [Test]
        public async Task UpdateAsync_WhenOwnerEditsRoom_PersistsNewName()
        {
            int roomId = this.testDb.LondonChatRoom.Id;
            RoomOperationStatus status = await this.roomService.UpdateAsync(
                roomId,
                this.testDb.GuestUser.Id,
                "Updated room");

            this.dbContext.ChangeTracker.Clear();
            string roomName = await this.dbContext.ChatRooms
                .Where(room => room.Id == roomId)
                .Select(room => room.Name)
                .SingleAsync();

            Assert.That(status, Is.EqualTo(RoomOperationStatus.Success));
            Assert.That(roomName, Is.EqualTo("Updated room"));
        }
    }
}
