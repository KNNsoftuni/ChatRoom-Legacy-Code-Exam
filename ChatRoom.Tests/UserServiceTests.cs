using System.Linq;
using System.Threading.Tasks;

using ChatRoom.Data;
using ChatRoom.Services;
using ChatRoom.Services.Contracts;
using ChatRoom.Services.Models;

using Microsoft.EntityFrameworkCore;

using NUnit.Framework;

namespace ChatRoom.Tests
{
    [TestFixture]
    public class UserServiceTests : UnitTestsBase
    {
        private IUserService userService;

        [SetUp]
        public void SetUp()
        {
            this.userService = new UserService(this.dbContext);
        }

        [Test]
        public async Task AddUserToRoomAsync_WhenOwnerAddsEligibleUser_AddsMembership()
        {
            RoomOperationStatus status = await this.userService.AddUserToRoomAsync(
                this.testDb.LondonChatRoom.Id,
                this.testDb.GuestUser.Id,
                this.testDb.UserMaria.Id);

            Assert.That(status, Is.EqualTo(RoomOperationStatus.Success));
            Assert.That(await this.dbContext.ChatRoomsUsers.AnyAsync(membership =>
                membership.ChatRoomId == this.testDb.LondonChatRoom.Id &&
                membership.ChatUserId == this.testDb.UserMaria.Id), Is.True);
        }

        [Test]
        public async Task AddUserToRoomAsync_WhenCallerIsNotOwner_DoesNotAddMembership()
        {
            RoomOperationStatus status = await this.userService.AddUserToRoomAsync(
                this.testDb.LondonChatRoom.Id,
                this.testDb.GuestUserTwo.Id,
                this.testDb.UserMaria.Id);

            Assert.That(status, Is.EqualTo(RoomOperationStatus.Forbidden));
            Assert.That(await this.dbContext.ChatRoomsUsers.AnyAsync(membership =>
                membership.ChatRoomId == this.testDb.LondonChatRoom.Id &&
                membership.ChatUserId == this.testDb.UserMaria.Id), Is.False);
        }

        [Test]
        public async Task AddUserToRoomAsync_WhenTargetDoesNotExist_ReturnsInvalidUser()
        {
            RoomOperationStatus status = await this.userService.AddUserToRoomAsync(
                this.testDb.LondonChatRoom.Id,
                this.testDb.GuestUser.Id,
                "missing-user");

            Assert.That(status, Is.EqualTo(RoomOperationStatus.InvalidUser));
        }

        [Test]
        public async Task AddUserToRoomAsync_WhenTargetIsAlreadyMember_DoesNotDuplicateMembership()
        {
            RoomOperationStatus status = await this.userService.AddUserToRoomAsync(
                this.testDb.LondonChatRoom.Id,
                this.testDb.GuestUser.Id,
                this.testDb.GuestUserTwo.Id);

            Assert.That(status, Is.EqualTo(RoomOperationStatus.AlreadyMember));
            Assert.That(await this.dbContext.ChatRoomsUsers.CountAsync(membership =>
                membership.ChatRoomId == this.testDb.LondonChatRoom.Id &&
                membership.ChatUserId == this.testDb.GuestUserTwo.Id), Is.EqualTo(1));
        }

        [Test]
        public async Task AddUserToRoomAsync_WhenRoomDoesNotExist_ReturnsNotFound()
        {
            RoomOperationStatus status = await this.userService.AddUserToRoomAsync(
                -1,
                this.testDb.GuestUser.Id,
                this.testDb.UserMaria.Id);

            Assert.That(status, Is.EqualTo(RoomOperationStatus.NotFound));
        }

        [Test]
        public async Task RemoveUserFromRoomAsync_WhenOwnerRemovesMember_RemovesMembership()
        {
            RoomOperationStatus status = await this.userService.RemoveUserFromRoomAsync(
                this.testDb.LondonChatRoom.Id,
                this.testDb.GuestUser.Id,
                this.testDb.GuestUserTwo.Id);

            Assert.That(status, Is.EqualTo(RoomOperationStatus.Success));
            Assert.That(await this.dbContext.ChatRoomsUsers.AnyAsync(membership =>
                membership.ChatRoomId == this.testDb.LondonChatRoom.Id &&
                membership.ChatUserId == this.testDb.GuestUserTwo.Id), Is.False);
        }

        [Test]
        public async Task RemoveUserFromRoomAsync_WhenCallerIsNotOwner_DoesNotRemoveMembership()
        {
            RoomOperationStatus status = await this.userService.RemoveUserFromRoomAsync(
                this.testDb.LondonChatRoom.Id,
                this.testDb.GuestUserTwo.Id,
                this.testDb.GuestUser.Id);

            Assert.That(status, Is.EqualTo(RoomOperationStatus.Forbidden));
            Assert.That(await this.dbContext.ChatRoomsUsers.AnyAsync(membership =>
                membership.ChatRoomId == this.testDb.LondonChatRoom.Id &&
                membership.ChatUserId == this.testDb.GuestUser.Id), Is.True);
        }

        [Test]
        public async Task RemoveUserFromRoomAsync_WhenOwnerTargetsSelf_PreservesOwnerMembership()
        {
            RoomOperationStatus status = await this.userService.RemoveUserFromRoomAsync(
                this.testDb.LondonChatRoom.Id,
                this.testDb.GuestUser.Id,
                this.testDb.GuestUser.Id);

            Assert.That(status, Is.EqualTo(RoomOperationStatus.NotMember));
            Assert.That(await this.dbContext.ChatRoomsUsers.AnyAsync(membership =>
                membership.ChatRoomId == this.testDb.LondonChatRoom.Id &&
                membership.ChatUserId == this.testDb.GuestUser.Id), Is.True);
        }

        [Test]
        public async Task RemoveUserFromRoomAsync_WhenTargetIsNotMember_ReturnsNotMember()
        {
            RoomOperationStatus status = await this.userService.RemoveUserFromRoomAsync(
                this.testDb.LondonChatRoom.Id,
                this.testDb.GuestUser.Id,
                this.testDb.UserMaria.Id);

            Assert.That(status, Is.EqualTo(RoomOperationStatus.NotMember));
        }

        [Test]
        public async Task RemoveUserFromRoomAsync_WhenRoomDoesNotExist_ReturnsNotFound()
        {
            RoomOperationStatus status = await this.userService.RemoveUserFromRoomAsync(
                -1,
                this.testDb.GuestUser.Id,
                this.testDb.GuestUserTwo.Id);

            Assert.That(status, Is.EqualTo(RoomOperationStatus.NotFound));
        }
    }
}
