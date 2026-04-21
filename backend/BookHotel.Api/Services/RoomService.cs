using BookHotelApi.Models;
using BookHotelApi.Repository;
using BookHotelApi.DTOs;
using System.ComponentModel.DataAnnotations;
using Microsoft.Extensions.Caching.Memory;

namespace BookHotelApi.Services
{
    public class RoomService
    {
        private readonly RoomRepo _roomRepo;
        private readonly IMemoryCache _cache;

        private const string CacheKeyRoomsList = "rooms_list";
        private const string CacheKeyAvailableRooms = "rooms_available";
        private static readonly TimeSpan CacheDuration = TimeSpan.FromMinutes(5);

        public RoomService(RoomRepo roomRepo, IMemoryCache cache)
        {
            _roomRepo = roomRepo;
            _cache = cache;
        }

        public List<RoomDto>? GetRooms()
        {
            return _cache.GetOrCreate(CacheKeyRoomsList, entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = CacheDuration;
                var rooms = _roomRepo.GetRooms();
                if (rooms == null) return null;
                return rooms.Select(RoomMapper.ToRoomDto).ToList();
            });
        }

        public RoomDto? GetRoomById(int roomId)
        {
            var cacheKey = $"room_{roomId}";
            return _cache.GetOrCreate(cacheKey, entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = CacheDuration;
                var room = _roomRepo.GetRoomById(roomId);
                if (room == null) return null;
                return RoomMapper.ToRoomDto(room);
            });
        }

        public List<RoomReceiveDto>? GetAvailableRooms()
        {
            return _cache.GetOrCreate(CacheKeyAvailableRooms, entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = CacheDuration;
                var rooms = _roomRepo.GetAvailableRooms();
                if (rooms == null) return null;
                return rooms.Select(RoomMapper.ToRoomReceiveDto).ToList();
            });
        }

        public List<RoomReceiveDto>? GetRoomsWithFilters(decimal? minPrice, decimal? maxPrice, int? minCapacity, int? maxCapacity, int? minStar, int? maxStar, string? roomName)
        {
            var rooms = _roomRepo.GetRoomsWithFilters(minPrice, maxPrice, minCapacity, maxCapacity, minStar, maxStar, roomName);
            if (rooms == null) return null;

            return rooms.Select(RoomMapper.ToRoomReceiveDto).ToList();
        }

        public RoomReceiveDto? GetAvailableRoomById(int roomId)
        {
            var cacheKey = $"room_available_{roomId}";
            return _cache.GetOrCreate(cacheKey, entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = CacheDuration;
                var room = _roomRepo.GetAvailableRoomById(roomId);
                if (room == null) return null;
                return RoomMapper.ToRoomReceiveDto(room);
            });
        }

        public int AddRoom(RoomCreateDto roomAdd)
        {

            try
            {
                if (_roomRepo.IsSameNameExists(roomAdd.RoomName))
                    throw new ValidationException("Une chambre avec ce nom existe déjà.");

                var room = RoomMapper.ToRoomEntity(roomAdd);

                var id = _roomRepo.AddRoom(room);
                InvalidateRoomCaches();
                return id;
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
                    throw new ValidationException("Une chambre avec ce nom existe déjà.");

                RoomMapper.UpdateRoomEntity(room, roomUpdate);
                _roomRepo.UpdateRoom(room);
                InvalidateRoomCaches(roomId);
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
                InvalidateRoomCaches(roomId);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Une erreur a été rencontrée lors de la suppression de la chambre.", ex);
            }
        }

        private void InvalidateRoomCaches(int? roomId = null)
        {
            _cache.Remove(CacheKeyRoomsList);
            _cache.Remove(CacheKeyAvailableRooms);
            if (roomId.HasValue)
            {
                _cache.Remove($"room_{roomId}");
                _cache.Remove($"room_available_{roomId}");
            }
        }
    }
}
