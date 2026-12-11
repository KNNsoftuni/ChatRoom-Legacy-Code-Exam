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
    public class MessageServiceTests : UnitTestsBase
    {
        private IMessageService messageService;
        private IRoomService roomService;

        [SetUp]
        public void SetUp()
        {
            this.messageService = new MessageService(this.dbContext);
            this.roomService = new RoomService(this.dbContext);
        }

        [Test]
        public async Task CreateAsync_WhenRoomMemberSendsMessage_PersistsMessageAndItCanBeRetrieved()
        {
            RoomOperationStatus status = await this.messageService.CreateAsync(
                this.testDb.LondonChatRoom.Id,
                this.testDb.GuestUser.Id,
                "A test message");

            this.dbContext.ChangeTracker.Clear();
            RoomDetailsResult result = await this.roomService.GetDetailsAsync(
                this.testDb.LondonChatRoom.Id,
                this.testDb.GuestUser.Id);
            var message = await this.dbContext.Messages
                .Where(item => item.ChatRoomId == this.testDb.LondonChatRoom.Id)
                .SingleAsync();

            Assert.That(status, Is.EqualTo(RoomOperationStatus.Success));
            Assert.That(result.Status, Is.EqualTo(RoomOperationStatus.Success));
            Assert.That(result.Details.Messages, Has.Count.EqualTo(1));
            Assert.That(result.Details.Messages[0].Content, Is.EqualTo("A test message"));
            Assert.That(result.Details.Messages[0].Owner, Is.EqualTo(this.testDb.GuestUser.UserName));
            Assert.That(message.OwnerId, Is.EqualTo(this.testDb.GuestUser.Id));
        }

        [Test]
        public async Task CreateAsync_WhenCallerIsNotRoomMember_RejectsMessage()
        {
            RoomOperationStatus status = await this.messageService.CreateAsync(
                this.testDb.LondonChatRoom.Id,
                this.testDb.UserMaria.Id,
                "Unauthorized message");

            Assert.That(status, Is.EqualTo(RoomOperationStatus.Forbidden));
            Assert.That(await this.dbContext.Messages.AnyAsync(message =>
                message.ChatRoomId == this.testDb.LondonChatRoom.Id), Is.False);
        }
    }
}
