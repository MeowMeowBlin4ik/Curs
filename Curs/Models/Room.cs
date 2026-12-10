using System;
using System.Collections.ObjectModel;

namespace Curs.Models
{
    public class RoomType : ObservableObject
    {
        private int _id;
        private string _name;
        private int _pricePerNight;
        private int _capacity;
        private string _description;

        public int Id
        {
            get => _id;
            set => SetProperty(ref _id, value);
        }

        public string Name
        {
            get => _name;
            set => SetProperty(ref _name, value);
        }

        public int PricePerNight
        {
            get => _pricePerNight;
            set => SetProperty(ref _pricePerNight, value);
        }

        public int Capacity
        {
            get => _capacity;
            set => SetProperty(ref _capacity, value);
        }

        public string Description
        {
            get => _description;
            set => SetProperty(ref _description, value);
        }

        public virtual ObservableCollection<Room> Rooms { get; set; } = new ObservableCollection<Room>();
    }

    public class Room : ObservableObject
    {
        private int _id;
        private int _roomTypeId;
        private int _floor;
        private int _number;
        private RoomStatus _status;
        private RoomType _roomType;

        public int Id
        {
            get => _id;
            set => SetProperty(ref _id, value);
        }

        public int RoomTypeId
        {
            get => _roomTypeId;
            set => SetProperty(ref _roomTypeId, value);
        }

        public virtual RoomType RoomType
        {
            get => _roomType;
            set => SetProperty(ref _roomType, value);
        }

        public int Floor
        {
            get => _floor;
            set => SetProperty(ref _floor, value);
        }

        public int Number
        {
            get => _number;
            set => SetProperty(ref _number, value);
        }

        //enum для кода, в БД не хранится
        public RoomStatus Status
        {
            get => _status;
            set => SetProperty(ref _status, value);
        }

        //текстовое представление для столбца status
        public string StatusText
        {
            get => _status.ToString();
            set
            {
                if (!Enum.TryParse(value, true, out RoomStatus parsed))
                    throw new InvalidOperationException("Неизвестный статус номера: " + value);
                Status = parsed;
            }
        }

        //подпись статуса для интерфейса
        public string StatusDisplay => Status == RoomStatus.Available ? "Свободен" : "Занят";

        public void SetStatus(RoomStatus newStatus)
        {
            Status = newStatus;
        }
    }
}