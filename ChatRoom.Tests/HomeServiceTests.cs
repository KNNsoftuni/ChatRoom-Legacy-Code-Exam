using System.Linq;
using System.Threading.Tasks;

using ChatRoom.Services;
using ChatRoom.Services.Contracts;

using NUnit.Framework;

namespace ChatRoom.Tests
{
    [TestFixture]
    public class HomeServiceTests : UnitTestsBase
    {
        private IRoomService roomService;

        [SetUp]
        public void SetUp()
        {
            this.roomService = new RoomService(this.dbContext);
        }

        [Test]
        public async Task GetUserRoomsAsync_ReturnsOnlyRoomsTheUserBelongsTo()
        {
            var rooms = await this.roomService.GetUserRoomsAsync(this.testDb.GuestUser.Id);

            Assert.That(rooms.Select(room => room.Id), Is.EquivalentTo(new[]
            {
                this.testDb.LondonChatRoom.Id,
                this.testDb.UniChatRoom.Id
            }));
            Assert.That(rooms.Single(room => room.Id == this.testDb.LondonChatRoom.Id).Name,
                Is.EqualTo(this.testDb.LondonChatRoom.Name));
        }

        [Test]
        public async Task GetUserRoomsAsync_WhenUserHasNoMemberships_ReturnsEmptyList()
        {
            var rooms = await this.roomService.GetUserRoomsAsync(this.testDb.UserMaria.Id);

            Assert.That(rooms, Is.Empty);
        }
    }
}
