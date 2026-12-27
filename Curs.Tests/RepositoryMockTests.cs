using System;
using System.Collections.Generic;
using System.Linq;
using Curs.Data.Repositories.Interfaces;
using Curs.Models;
using Moq;
using NUnit.Framework;

namespace Curs.Tests
{
    [TestFixture]
    public class RepositoryMockTests
    {
        private Mock<IBookingRepository> _bookingRepoMock;
        private Mock<IRoomRepository> _roomRepoMock;
        private Mock<IGuestRepository> _guestRepoMock;
        private List<Booking> _fakeBookings;
        private List<Room> _fakeRooms;
        private List<Guest> _fakeGuests;

        [SetUp]
        public void Setup()
        {
            //подменные данные
            _fakeRooms = new List<Room>
            {
                new Room { Id = 1 },
                new Room { Id = 2 }
            };

            _fakeGuests = new List<Guest>
            {
                new Guest { Id = 1, FullName = "Иванов Иван", Phone = "+79001234567" },
                new Guest { Id = 2, FullName = "Петров Пётр", Phone = "+79007654321" }
            };

            _fakeBookings = new List<Booking>
            {
                new Booking
                {
                    Id = 1,
                    RoomId = 1,
                    GuestId = 1,
                    CheckInDate = DateTime.Today.AddDays(1),
                    CheckOutDate = DateTime.Today.AddDays(3),
                    BookingStatus = BookingStatus.Reserved
                }
            };

            //настройка моков репозиториев
            _bookingRepoMock = new Mock<IBookingRepository>();
            _roomRepoMock = new Mock<IRoomRepository>();
            _guestRepoMock = new Mock<IGuestRepository>();

            //мок возвращает подменный список
            _bookingRepoMock.Setup(r => r.GetAll(It.IsAny<int?>()))
                .Returns((int? guestId) =>
                    guestId.HasValue
                        ? _fakeBookings.Where(b => b.GuestId == guestId.Value).ToList()
                        : _fakeBookings.ToList());

            _bookingRepoMock.Setup(r => r.GetById(It.IsAny<int>()))
                .Returns((int id) => _fakeBookings.FirstOrDefault(b => b.Id == id));

            _roomRepoMock.Setup(r => r.GetById(It.IsAny<int>()))
                .Returns((int id) => _fakeRooms.FirstOrDefault(r => r.Id == id));

            _roomRepoMock.Setup(r => r.GetAll())
                .Returns(_fakeRooms);

            _guestRepoMock.Setup(r => r.GetAll())
                .Returns(_fakeGuests);

            _guestRepoMock.Setup(r => r.GetUnlinkedGuests())
                .Returns(_fakeGuests.Where(g => g.UserId == null).ToList());
        }

        [Test]
        public void BookingRepositoryMock_GetAll_ReturnsMockList()
        {
            var result = _bookingRepoMock.Object.GetAll();

            Assert.AreEqual(1, result.Count);
            Assert.AreEqual(BookingStatus.Reserved, result[0].BookingStatus);
        }

        [Test]
        public void BookingRepositoryMock_GetById_FindsFromMockList()
        {
            var result = _bookingRepoMock.Object.GetById(1);

            Assert.IsNotNull(result);
            Assert.AreEqual(1, result.Id);
        }

        [Test]
        public void BookingRepositoryMock_GetById_NotFound_ReturnsNull()
        {
            var result = _bookingRepoMock.Object.GetById(999);
            Assert.IsNull(result);
        }

        [Test]
        public void RoomRepositoryMock_GetById_ReturnsRoomFromMock()
        {
            var room = _roomRepoMock.Object.GetById(1);
            Assert.IsNotNull(room);
            Assert.AreEqual(1, room.Id);
        }

        [Test]
        public void GuestRepositoryMock_GetAll_ReturnsTwoGuests()
        {
            var guests = _guestRepoMock.Object.GetAll();
            Assert.AreEqual(2, guests.Count);
        }

        [Test]
        public void BookingRepositoryMock_Add_CanBeVerified()
        {
            var newBooking = new Booking { Id = 10, RoomId = 2 };
            _bookingRepoMock.Object.Add(newBooking);

            _bookingRepoMock.Verify(r => r.Add(It.IsAny<Booking>()), Times.Once);
        }
    }
}
