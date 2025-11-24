using BookHotelApi.Models;
using BookHotelApi.Repository;
using BookHotelApi.DTOs;
using System.ComponentModel.DataAnnotations;

namespace BookHotelApi.Services
{
    public class RoomService
    {
        private readonly RoomRepo _roomRepo;

        public RoomService(RoomRepo roomRepo)
        {
            _roomRepo = roomRepo;
        }

        public List<RoomDto>? GetRooms()
        {
            var rooms = _roomRepo.GetRooms();
            if (rooms == null) return null;

            return rooms.Select(RoomMapper.ToRoomDto).ToList();
        }

        public RoomDto? GetRoomById(int roomId)
        {
            var room = _roomRepo.GetRoomById(roomId);
            if (room == null) return null;

            return RoomMapper.ToRoomDto(room);
        }

        public List<RoomReceiveDto>? GetAvailableRooms()
        {
            var rooms = _roomRepo.GetAvailableRooms();
            if (rooms == null) return null;

            return rooms.Select(RoomMapper.ToRoomReceiveDto).ToList();
        }

        public List<RoomReceiveDto>? GetRoomsWithFilters(decimal? minPrice, decimal? maxPrice, int? minCapacity, int? maxCapacity, int? minStar, int? maxStar, string? roomName)
        {
            var rooms = _roomRepo.GetRoomsWithFilters(minPrice, maxPrice, minCapacity, maxCapacity, minStar, maxStar, roomName);
            if (rooms == null) return null;

            return rooms.Select(RoomMapper.ToRoomReceiveDto).ToList();
        }

        public RoomReceiveDto? GetAvailableRoomById(int roomId)
        {
            var room = _roomRepo.GetAvailableRoomById(roomId);
            if (room == null) return null;

            return RoomMapper.ToRoomReceiveDto(room);
        }

        public int AddRoom(RoomCreateDto roomAdd)
        {

            try
            {
                if (_roomRepo.IsSameNameExists(roomAdd.RoomName))
                    throw new ValidationException("Une chambre avec le même nom existe déjà.");

                var room = RoomMapper.ToRoomEntity(roomAdd);

                return _roomRepo.AddRoom(room);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Une erreur a été rencontrée lors de la création de la chambre.", ex);
            }
        }

        public void UpdateRoom(int roomId, RoomUpdateDto roomUpdate)
        {
            try
            {
                var room = _roomRepo.GetRoomById(roomId);
                if (room == null)
                    throw new KeyNotFoundException("La chambre n'existe pas.");

                if (_roomRepo.IsSameNameExists(roomUpdate.RoomName, roomId))
                    throw new ValidationException("Une chambre avec le même nom existe déjà.");

                RoomMapper.UpdateRoomEntity(room, roomUpdate);
                _roomRepo.UpdateRoom(room);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Une erreur a été rencontrée lors de la mise à jour de la chambre.", ex);
            }
        }

        public void DeleteRoom(int roomId)
        {

            try
            {
                var room = _roomRepo.GetRoomById(roomId);
                if (room == null)
                    throw new KeyNotFoundException("La chambre n'existe pas.");

                _roomRepo.DeleteRoom(room);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Une erreur a été rencontrée lors de la suppression de la chambre.", ex);
            }
        }
    }
}
