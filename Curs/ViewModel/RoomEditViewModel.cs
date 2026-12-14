using System;
using System.Collections.ObjectModel;
using System.Linq;
using Curs.Models;

namespace Curs.ViewModels
{
    public class RoomEditViewModel : ObservableObject
    {
        private int _number;
        private int _floor;
        private RoomType _selectedRoomType;
        private string _errorMessage;

        public RoomEditViewModel(System.Collections.Generic.IEnumerable<RoomType> roomTypes, Room room = null)
        {
            RoomTypes = new ObservableCollection<RoomType>(roomTypes ?? new RoomType[0]);
            Title = room == null ? "Добавление номера" : "Редактирование номера";
            if (room != null)
            {
                Number = room.Number;
                Floor = room.Floor;
                SelectedRoomType = RoomTypes.FirstOrDefault(x => x.Id == room.RoomTypeId);
            }
            else
            {
                Floor = 1;
                SelectedRoomType = RoomTypes.FirstOrDefault();
            }
            SaveCommand = new RelayCommand(_ => Save());
            CancelCommand = new RelayCommand(_ => RequestClose?.Invoke(false));
        }

        public ObservableCollection<RoomType> RoomTypes { get; }
        public string Title { get; }
        public int Number { get => _number; set => SetProperty(ref _number, value); }
        public int Floor { get => _floor; set => SetProperty(ref _floor, value); }
        public RoomType SelectedRoomType { get => _selectedRoomType; set => SetProperty(ref _selectedRoomType, value); }
        public string ErrorMessage { get => _errorMessage; set => SetProperty(ref _errorMessage, value); }
        public RelayCommand SaveCommand { get; }
        public RelayCommand CancelCommand { get; }
        public event Action<bool?> RequestClose;

        private void Save()
        {
            if (Number <= 0) { ErrorMessage = "Введите положительный номер комнаты."; return; }
            if (Floor <= 0) { ErrorMessage = "Введите положительный этаж."; return; }
            if (SelectedRoomType == null) { ErrorMessage = "Выберите тип номера."; return; }
            ErrorMessage = null;
            RequestClose?.Invoke(true);
        }
    }
}
